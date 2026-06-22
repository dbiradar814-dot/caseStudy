using System.ComponentModel.DataAnnotations;
namespace Profile.Api.DTOs;

public record AddressDto(
    int AddressId,

    [Required(ErrorMessage = "Street is required")]
    [StringLength(100)]
    string Street, 
    
    [Required(ErrorMessage = "City is required")]
    [StringLength(100)]
    string City,
    
    [Required(ErrorMessage = "State is required")]
    [StringLength(100)]
    string State,
    
    [Required(ErrorMessage = "Country is required")]
    [StringLength(100)]
    string Country,
    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be exactly 6 digits")]
    string Pincode);
