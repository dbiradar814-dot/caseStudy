using System.ComponentModel.DataAnnotations;
namespace Profile.Api.DTOs;

public record LoginDto(
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    string Email,

    [Required(ErrorMessage = "Password is required.")]
    string Password);