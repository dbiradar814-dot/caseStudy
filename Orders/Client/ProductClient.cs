using System.Net.Http.Json;
using Orders.DTOs;
using System.Net.Http.Headers;

namespace Orders.Clients;

public class ProductClient
{
    private readonly HttpClient _http;

        public ProductClient(HttpClient http, IHttpContextAccessor accessor)
{
    _http = http;
    
    var token = accessor.HttpContext?.Request.Headers["Authorization"].ToString();

    if (!string.IsNullOrEmpty(token))
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
    }
}

    public async Task<bool> ReduceStockAsync(int productId, int quantity)
{
    var response = await _http.PostAsJsonAsync(
        $"api/product/{productId}/reduce-stock",
        new { Quantity = quantity }
    );

    return response.IsSuccessStatusCode;
}

    public async Task<ProductDto?> GetProductAsync(int productId)
    {
        var response = await _http.GetAsync($"api/product/{productId}");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

}