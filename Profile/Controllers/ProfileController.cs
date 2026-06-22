using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Profile.Data;
using Profile.Api.DTOs;
using Profile.Models;
using System.Security.Claims;
using profile.clients;

namespace Profile.Api.Controllers;

[ApiController]
[Route("api/profile")]
public class UsersController : ControllerBase
{
    private readonly ProfileDbContext _db;
    private readonly IEmailClient _emailClient;
    private readonly IConfiguration _config;
    private readonly CartClient _cartClient;

    public UsersController(ProfileDbContext db, IEmailClient emailClient, IConfiguration config, CartClient cartClient)
    {
        _db = db;
        _emailClient = emailClient;
        _config = config;
        _cartClient = cartClient;
    }

    private static List<AddressDto> MapAddresses(ICollection<Address> addresses) =>
        addresses.Select(a => new AddressDto(a.AddressId, a.Street, a.City, a.State, a.Country, a.Pincode)).ToList();

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var list = await _db.Users.Include(u => u.Role).Include(u => u.Addresses).ToListAsync();
        return Ok(list.Select(u => new UserDto(u.Id, u.Username, u.Email, u.RoleId, u.Role!.Name, u.Phone, MapAddresses(u.Addresses))));
    }

    [Authorize(Roles = "Admin,User")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var u = await _db.Users.Include(x => x.Role).Include(x => x.Addresses).FirstOrDefaultAsync(x => x.Id == id);
        if (u == null) return NotFound();
        return Ok(new UserDto(u.Id, u.Username, u.Email, u.RoleId, u.Role!.Name, u.Phone, MapAddresses(u.Addresses)));
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegistrationDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict(new { message = "Email already in use" });

        var adminEmail = _config["AdminEmail"] ?? "";
        var roleId = dto.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) ? 1 : 2;

        var entity = new UserProfile
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            RoleId = roleId,
            Addresses = dto.Addresses.Select(a => new Address
            {
                Street = a.Street,
                City = a.City,
                State = a.State,
                Country = a.Country,
                Pincode = a.Pincode
            }).ToList()
        };

        _db.Users.Add(entity);
        await _db.SaveChangesAsync();

        await _emailClient.Send(entity.Email, "Registration Successful", $"Hi {entity.Username},\nWelcome to EShoppingZone!");

        var role = (await _db.Roles.FindAsync(entity.RoleId))!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            new UserDto(entity.Id, entity.Username, entity.Email, entity.RoleId, role.Name, entity.Phone, MapAddresses(entity.Addresses)));
    }

    [Authorize(Roles = "User,Admin")]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _db.Users.Include(x => x.Role).Include(x => x.Addresses).FirstOrDefaultAsync(x => x.Id == id);
        if (user == null) return NotFound();
        return Ok(new UserDto(user.Id, user.Username, user.Email, user.RoleId, user.Role!.Name, user.Phone, MapAddresses(user.Addresses)));
    }

    [Authorize(Roles = "User,Admin")]
    [HttpPost("addresses")]
    public async Task<IActionResult> AddAddress([FromBody] AddressDto dto)
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var address = new Address { UserId = id, Street = dto.Street, City = dto.City, State = dto.State, Country = dto.Country, Pincode = dto.Pincode };
        _db.Addresses.Add(address);
        await _db.SaveChangesAsync();
        return Ok(new AddressDto(address.AddressId, address.Street, address.City, address.State, address.Country, address.Pincode));
    }

    [Authorize(Roles = "User,Admin")]
    [HttpDelete("addresses/{addressId:int}")]
    public async Task<IActionResult> DeleteAddress(int addressId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var address = await _db.Addresses.FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);
        if (address == null) return NotFound();
        _db.Addresses.Remove(address);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/promote/{id:int}")]
    public async Task<IActionResult> Promote(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.RoleId = 1; // Admin
        await _db.SaveChangesAsync();
        return Ok(new { message = $"User {user.Username} promoted to Admin." });
    }

    [Authorize(Roles = "User,Admin")]
    [HttpDelete]
    public async Task<IActionResult> Delete()
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        await _cartClient.Clear(id);
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "User,Admin")]
    [HttpPut("changePassword")]
    public async Task<IActionResult> ChangePassword([FromQuery] string oldPassword, [FromQuery] string newPassword)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null || !BCrypt.Net.BCrypt.Verify(oldPassword, user.Password)) return NotFound();
        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
