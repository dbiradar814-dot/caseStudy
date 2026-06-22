using System.Net.Http.Json;
using Orders.DTOs;
using System.Net.Http.Headers;

namespace Orders.Clients;

public class CartClient
{
    private readonly HttpClient _http;

    public CartClient(HttpClient http, IHttpContextAccessor accessor)
{
    _http = http;
    
    var token = accessor.HttpContext?.Request.Headers["Authorization"].ToString();

    if (!string.IsNullOrEmpty(token))
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
    }
}

    public async Task<List<CartItemDto>?> GetUserCart(int userId)
    {
        return await _http.GetFromJsonAsync<List<CartItemDto>>($"api/cart/user/{userId}");
    }

    public async Task ClearCart(int userId)
    {
        await _http.DeleteAsync($"api/cart/clear/{userId}");
    }
}