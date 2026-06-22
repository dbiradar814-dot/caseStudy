using System.ComponentModel.DataAnnotations;
namespace Profile.Models;

public class Address
{
    public int AddressId { get; set; }

    public int UserId { get; set; }
    public UserProfile? User { get; set; }

    [Required]
    [MaxLength(200)]
    public string Street { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string State { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = "";

    [Required]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits.")]
    public string Pincode { get; set; } = "";
}