using Cart.Models;

namespace Cart.Repository;

public interface ICartRepository
{
    Cart.Models.Cart? GetByUserId(int userId);
    Cart.Models.Cart CreateForUser(int userId); 
    bool Save(Cart.Models.Cart cart);       
    bool Clear(int userId);
    bool RemoveItem(int userId, int itemId);
}