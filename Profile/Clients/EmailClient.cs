namespace profile.clients;
using System.Net.Http;
using System.Net.Http.Json;

public interface IEmailClient
{
    Task Send(string to, string subject, string body);
}

public class EmailClient : IEmailClient
{
    private readonly HttpClient _http;

    public EmailClient(HttpClient http)
    {
        _http = http;
    }

    public async Task Send(string to, string subject, string body)
    {
        await _http.PostAsJsonAsync("api/email/send", new {
            To = to,
            Subject = subject,
            Body = body
        });
    }
}