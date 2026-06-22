using System.Net.Http;
using System.Net.Http.Json;
namespace order.clients;
public class EmailClient
{
    private readonly HttpClient _http;

    public EmailClient(HttpClient http)
    {
        _http=http;
    }

    public async Task Send(string to, string subject, string body,bool isHtml)
    {
        await _http.PostAsJsonAsync("api/email/send", new {
            To = to,
            Subject = subject,
            Body = body,
            isHtml=true
        });
    }
}