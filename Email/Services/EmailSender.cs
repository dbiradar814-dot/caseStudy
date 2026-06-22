
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Email.Models;

namespace Email.serv;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public EmailSender(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(EmailRequest request)
    {
        var smtp = _config.GetSection("Smtp");

        var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]))
        {
            Credentials = new NetworkCredential(smtp["Username"], smtp["Password"]),
            EnableSsl = true
        };

        var mail = new MailMessage
        {
            From = new MailAddress(smtp["Username"]),
            Subject = request.Subject,
            Body = request.Body,
            IsBodyHtml = true
        };

        mail.To.Add(request.To);

        await client.SendMailAsync(mail);
    }
}