using System.Net.Http.Json;
using Orders.DTOs;
using System.Net.Http.Headers;

namespace Orders.Clients;

public class ProfileClient
{
    private readonly HttpClient _http;

        public ProfileClient(HttpClient http, IHttpContextAccessor accessor)
{
    _http = http;
    
    var token = accessor.HttpContext?.Request.Headers["Authorization"].ToString();

    if (!string.IsNullOrEmpty(token))
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
    }
}

    public async Task<ProfileDto?> GetUser(int userId)
    {
        return await _http.GetFromJsonAsync<ProfileDto>($"api/profile/{userId}");
    }

}