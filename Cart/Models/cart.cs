namespace Cart.Models;

public class Cart
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public List<CartItem> Items { get; set; } = new();

    public decimal Subtotal => Items.Sum(i => i.Price * i.Quantity);
    public int TotalItems => Items.Sum(i => i.Quantity);
}