namespace Orders.DTOs;

public record AddressDto(int AddressId, string Street, string City, string State, string Country, string Pincode);

public record ProfileDto(int Id, string Username, string Email, int RoleId, string RoleName, string? Phone = null, List<AddressDto>? Addresses = null);