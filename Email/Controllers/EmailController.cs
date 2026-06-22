namespace Email.controller;
using Microsoft.AspNetCore.Mvc;
using Email.serv;
using Email.Models;
using System.Threading.Tasks;

[ApiController]
[Route("api/email")]
public class EmailController : ControllerBase
{
    private readonly IEmailSender _sender;

    public EmailController(IEmailSender sender)
    {
        _sender = sender;
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] EmailRequest req)
    {
        await _sender.SendEmailAsync(req);
        return Ok("Email sent");
    }
}