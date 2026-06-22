using Microsoft.EntityFrameworkCore;
using Cart.Data;
using Cart.Models;

namespace Cart.Repository;

public class CartRepository : ICartRepository
{
    private readonly CartDbContext _db;

    public CartRepository(CartDbContext db) => _db = db;

    public Cart.Models.Cart? GetByUserId(int userId)
    {
        return _db.Carts
                  .Include(c => c.Items)
                  .AsNoTracking()
                  .FirstOrDefault(c => c.UserId == userId);
    }

    public Cart.Models.Cart CreateForUser(int userId)
    {
        var existing = _db.Carts.FirstOrDefault(c => c.UserId == userId);
        if (existing is not null) return existing;

        var cart = new Cart.Models.Cart { UserId = userId };
        _db.Carts.Add(cart);
        _db.SaveChanges();
        return cart;
    }

    public bool Save(Cart.Models.Cart cart)
    {
        var exists = _db.Carts.Include(c => c.Items).FirstOrDefault(c => c.Id == cart.Id);
        if (exists is null)
        {
            _db.Carts.Add(cart);
        }
        else
        {
            _db.Entry(exists).CurrentValues.SetValues(cart);

            
            foreach (var existingItem in exists.Items.ToList())
            {
                if (!cart.Items.Any(i => i.Id == existingItem.Id))
                    _db.CartItems.Remove(existingItem);
            }
           
            foreach (var item in cart.Items)
            {
                var tracked = exists.Items.FirstOrDefault(i => i.Id == item.Id);
                if (tracked is null)
                {
                    item.CartId = exists.Id;
                    _db.CartItems.Add(item);
                }
                else
                {
                    _db.Entry(tracked).CurrentValues.SetValues(item);
                }
            }
        }

        _db.SaveChanges();
        return true;
    }

    public bool Clear(int userId)
    {
        var cart = _db.Carts.Include(c => c.Items).FirstOrDefault(c => c.UserId == userId);
        if (cart is null) return false;

        _db.CartItems.RemoveRange(cart.Items);
        _db.SaveChanges();
        return true;
    }

    public bool RemoveItem(int userId, int itemId)
    {
        var cart = _db.Carts.Include(c => c.Items).FirstOrDefault(c => c.UserId == userId);
        if (cart is null) return false;

        var target = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (target is null) return false;

        _db.CartItems.Remove(target);
        _db.SaveChanges();
        return true;
    }
}