using System.ComponentModel.DataAnnotations;
namespace Orders.DTOs;

public class PlaceOrderDto
{
    [Required(ErrorMessage = "AddressId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid AddressId.")]
    public int AddressId { get; set; }
}