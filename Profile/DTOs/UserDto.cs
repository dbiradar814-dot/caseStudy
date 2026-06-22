namespace Profile.Api.DTOs;
using Profile.Models;

public record UserDto(int Id, string Username, string Email, int RoleId, string RoleName, string? Phone = null, List<AddressDto>? Addresses = null);