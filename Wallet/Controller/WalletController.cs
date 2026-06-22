using Microsoft.AspNetCore.Mvc;
using Wallet.Services;
using Microsoft.AspNetCore.Authorization;
using dd;
namespace Wallet.Controllers;
using System.Security.Claims;

[ApiController]
[Route("api/wallet")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _service;
    public WalletController(IWalletService service) => _service = service;

    [HttpPost("create")]
    [Authorize(Roles="User")]
    public IActionResult Create()
    {
        var userId= int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var w = _service.GetOrCreate(userId);
        return Ok(new { w.UserId, w.Balance });
    }

    [HttpGet("balance")]
    [Authorize(Roles="User")]
    public IActionResult Balance(){
        var userId= int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
         return Ok(new { userId, balance = _service.GetBalance(userId) });
    }

    [HttpPost("credit")]
    [Authorize(Roles="User")]
    public IActionResult Credit([FromBody] DeductDto dto)
    {
        var userId= int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var w = _service.Credit(userId, dto.Amount);
        return Ok(new { w.UserId, w.Balance });
    }
    
    
    [Authorize(Roles="User")]
    [HttpPost("{userId:int}/deduct")]
    public IActionResult Debit(int userId, [FromBody] DeductDto dto)
    {

         Console.WriteLine("Inside Debit Function OF WalletController");

        if (userId != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value))
        {
            return BadRequest("wrong user");
        }

        Console.WriteLine(dto.Amount);

        var wallet = _service.Debit(userId, dto.Amount);

        return Ok(new { wallet.UserId, wallet.Balance });
    }


    [HttpGet("transactions")]
    [Authorize(Roles="User")]
    public IActionResult Transactions(){
        var userId= int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
         return Ok(_service.GetTransactions(userId).Select(t => new {
            t.Id, t.Type, t.Amount, t.OccurredAtUtc
        }));
    }
}

