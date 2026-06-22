using Product.Models;
using Product.Repository;
using Product.Data;
using product.Dtos;

namespace Product.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly ProductDbContext _db;

    public ProductService(IProductRepository repo, ProductDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public List<ProductItem> GetAll() => _repo.GetAll();
    public ProductDto? GetById(int id) => _repo.GetById(id);

    public ProductItem Create(ProductItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Name)) throw new Exception("Name is required");
        if (item.Price < 0) throw new Exception("Price cannot be negative");
        if (item.Stock < 0) throw new Exception("Stock cannot be negative");
        if (!_db.Categories.Any(c => c.Id == item.CategoryId)) throw new Exception("Invalid CategoryId");
        return _repo.Add(item);
    }

    public bool Update(int id, ProductItem item) { item.Id = id; return _repo.Update(item); }
    public bool Delete(int id) => _repo.Delete(id);
    public List<ProductItem> SearchByName(string name) => _repo.SearchByName(name);
    public List<ProductItem> GetByCategory(string category) => _repo.GetByCategory(category);
    public List<ProductItem> GetByPriceRange(decimal min, decimal max) => _repo.GetByPriceRange(min, max);
    public bool UpdateStock(int id, int delta) => _repo.UpdateStock(id, delta);
}