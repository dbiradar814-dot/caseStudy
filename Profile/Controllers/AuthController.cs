using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Profile.Data;
using Profile.Api.DTOs;
using Profile.Api.Services;
using Profile.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Profile.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ProfileDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(ProfileDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            return Unauthorized(new { message = "Invalid email or password" });

        var token = _tokens.CreateToken(user);

        return Ok(new
        {
            token,
            user = new { user.Id, user.Username, user.Email, role = user.Role!.Name }
        });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var raw = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(raw);

        _db.BlacklistedTokens.Add(new BlacklistedToken
        {
            Token = raw,
            ExpiresAt = jwt.ValidTo
        });
        await _db.SaveChangesAsync();

        return Ok(new { message = "Logged out successfully." });
    }
}