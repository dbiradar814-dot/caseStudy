using System.Net.Http.Json;
using CartServ.DTOs;

namespace CartServ.Clients;

public class ProductClient
{
    private readonly HttpClient _http;

    public ProductClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ProductDto?> GetProductAsync(int productId)
    {
        try
        {
            return await _http.GetFromJsonAsync<ProductDto>($"api/product/{productId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}