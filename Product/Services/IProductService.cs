using Product.Models;
using product.Dtos;
namespace Product.Services;

public interface IProductService
{
    List<ProductItem> GetAll();
    ProductDto? GetById(int id);
    ProductItem Create(ProductItem item);
    bool Update(int id, ProductItem item);
    bool Delete(int id);
    List<ProductItem> SearchByName(string name);
    List<ProductItem> GetByCategory(string category);
    List<ProductItem> GetByPriceRange(decimal min, decimal max);
    bool UpdateStock(int id, int delta);
}