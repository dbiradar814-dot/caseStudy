using System.ComponentModel.DataAnnotations;
namespace product.Dtos;

public class ReduceStockDto
{
    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
}