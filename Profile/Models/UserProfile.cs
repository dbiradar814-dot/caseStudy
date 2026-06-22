using System.ComponentModel.DataAnnotations;
namespace Profile.Models;

public class UserProfile
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(20, ErrorMessage = "Password cannot exceed 20 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Phone is required.")]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();

    public int RoleId { get; set; }
    public Role? Role { get; set; }
}