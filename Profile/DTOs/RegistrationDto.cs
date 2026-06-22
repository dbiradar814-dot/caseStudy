using System.ComponentModel.DataAnnotations;
namespace Profile.Api.DTOs;

public class RegistrationDto
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(20, ErrorMessage = "Password cannot exceed 20 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "phone number must be exactly 10 digits")]
    public string? Phone { get; set; }

    public List<AddressDto> Addresses { get; set; } = new();
}