namespace Cart.Models;
using System.Text.Json.Serialization;
public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }
    [JsonIgnore]
    public Cart? Cart { get; set; }

    public int ProductId { get; set; } 

    public string ProductName{get;set;}         
    public decimal Price { get; set; }    
    public int Quantity { get; set; }
}