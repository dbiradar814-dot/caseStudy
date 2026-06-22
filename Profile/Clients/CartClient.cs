namespace profile.clients;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

public class CartClient
{
    private readonly HttpClient _http;

    public CartClient(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;

        var token = accessor.HttpContext?.Request.Headers["Authorization"].ToString();
        if (!string.IsNullOrEmpty(token))
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
    }

    public async Task Clear(int userId)
    {
        await _http.DeleteAsync($"api/cart/clear/{userId}");
    }
}