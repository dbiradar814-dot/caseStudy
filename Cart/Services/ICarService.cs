using Cart.Models;

namespace Cart.Services;

public interface ICartService
{
    Cart.Models.Cart GetOrCreate(int userId);
    Cart.Models.Cart Get(int userId);

    Cart.Models.Cart AddItem(int userId, int productId, string productName, decimal unitPrice, int quantity);
    Cart.Models.Cart UpdateItemQuantity(int userId, int itemId, int newQuantity);
    bool RemoveItem(int userId, int itemId);
    bool Clear(int userId);
}