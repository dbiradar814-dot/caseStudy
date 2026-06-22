using System.Net.Http.Json;
using System.Net.Http.Headers;
namespace Orders.Clients;

public class WalletClient
{
    private readonly HttpClient _http;

    public WalletClient(HttpClient http, IHttpContextAccessor accessor)
{
    _http = http;
    
    var token = accessor.HttpContext?.Request.Headers["Authorization"].ToString();

    if (!string.IsNullOrEmpty(token))
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
    }
}

    public async Task<bool> Deduct(int userId, decimal amount)
    {
         Console.WriteLine(" **************** "+amount);
        var response = await _http.PostAsJsonAsync($"api/wallet/{userId}/deduct", new{ Amount=amount });
        Console.WriteLine("+++++"+response.StatusCode);
        return response.IsSuccessStatusCode;
    }
}