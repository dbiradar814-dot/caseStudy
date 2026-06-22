using Cart.Models;
using Cart.Repository;

namespace Cart.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _repo;

    public CartService(ICartRepository repo) => _repo = repo;

    public Cart.Models.Cart GetOrCreate(int userId)
    {
        var cart = _repo.GetByUserId(userId);
        return cart ?? _repo.CreateForUser(userId);
    }

    public Cart.Models.Cart Get(int userId)
    {
        var cart = _repo.GetByUserId(userId);
        if (cart is null) throw new Exception("Cart not found for user.");
        return cart;
    }

    public Cart.Models.Cart AddItem(int userId, int productId, string productName, decimal unitPrice, int quantity)
    {
        if (quantity <= 0) throw new Exception("Quantity must be >= 1.");
        if (unitPrice < 0) throw new Exception("UnitPrice cannot be negative.");

        var cart = _repo.GetByUserId(userId) ?? _repo.CreateForUser(userId);

        var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
        {
            cart.Items.Add(new CartItem
            {
                ProductId = productId,
                ProductName=productName,
                Price = unitPrice,
                Quantity = quantity
            });
        }
        else
        {
            existing.Quantity += quantity;
        }

        _repo.Save(cart);
        return _repo.GetByUserId(userId)!;
    }

    public Cart.Models.Cart UpdateItemQuantity(int userId, int itemId, int newQuantity)
    {
        if (newQuantity < 0) throw new Exception("Quantity cannot be negative.");

        var cart = _repo.GetByUserId(userId) ?? throw new Exception("Cart not found.");
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId) ?? throw new Exception("Item not found.");

        if (newQuantity == 0)
        {
            cart.Items.Remove(item);
        }
        else
        {
            item.Quantity = newQuantity;
        }

        _repo.Save(cart);
        return _repo.GetByUserId(userId)!;
    }

    public bool RemoveItem(int userId, int itemId) => _repo.RemoveItem(userId, itemId);

    public bool Clear(int userId) => _repo.Clear(userId);
}