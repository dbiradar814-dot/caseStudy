using Microsoft.EntityFrameworkCore;
using Product.Data;
using Product.Models;
using product.Dtos;

namespace Product.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _db;

    public ProductRepository(ProductDbContext db) => _db = db;

    public List<ProductItem> GetAll()
        => _db.Products.Include(p => p.Category).AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Id).ToList();

    public ProductDto? GetById(int id)
    {
        var item = _db.Products.Include(p => p.Category).AsNoTracking().FirstOrDefault(p => p.Id == id && p.IsActive);
        if (item == null) return null;
        return new ProductDto { Id = item.Id, Name = item.Name, Price = item.Price, Stock = item.Stock };
    }

    public ProductItem Add(ProductItem item)
    {
        _db.Products.Add(item);
        _db.SaveChanges();
        return item;
    }

    public bool Update(ProductItem item)
    {
        var exists = _db.Products.Any(p => p.Id == item.Id && p.IsActive);
        if (!exists) return false;

        _db.Products.Update(item);
        _db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var tracked = _db.Products.FirstOrDefault(p => p.Id == id);
        if (tracked is null) return false;

        tracked.IsActive = false;
        _db.SaveChanges();
        return true;
    }

    public List<ProductItem> SearchByName(string name)
    {
        name = name?.Trim() ?? "";
        return _db.Products.Include(p => p.Category).AsNoTracking()
                 .Where(p => p.IsActive && p.Name.Contains(name))
                 .OrderBy(p => p.Name)
                 .ToList();
    }

    public List<ProductItem> GetByCategory(string category)
    {
        category = category?.Trim() ?? "";
        return _db.Products.Include(p => p.Category).AsNoTracking()
                 .Where(p => p.IsActive && p.Category!.Name == category)
                 .OrderBy(p => p.Name)
                 .ToList();
    }

    public List<ProductItem> GetByPriceRange(decimal min, decimal max)
    {
        if (min > max) (min, max) = (max, min);
        return _db.Products.Include(p => p.Category).AsNoTracking()
                 .Where(p => p.IsActive && p.Price >= min && p.Price <= max)
                 .OrderBy(p => p.Price)
                 .ToList();
    }

    public bool UpdateStock(int id, int delta)
    {
        var tracked = _db.Products.FirstOrDefault(p => p.Id == id && p.IsActive);
        if (tracked is null) return false;

        var newStock = tracked.Stock + delta;
        if (newStock < 0) return false; 

        tracked.Stock = newStock;
        _db.SaveChanges();
        return true;
    }
}