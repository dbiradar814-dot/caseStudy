namespace Email.serv;
using Email.Models;

    public interface IEmailSender
    {
        Task SendEmailAsync(EmailRequest request);
    }
