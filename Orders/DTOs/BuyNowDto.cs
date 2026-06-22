using System.ComponentModel.DataAnnotations;
namespace Orders.DTOs;

public class BuyNowDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int AddressId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
