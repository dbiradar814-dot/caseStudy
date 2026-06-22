using Product.Models;
using product.Dtos;
namespace Product.Repository;

public interface IProductRepository
{
    List<ProductItem> GetAll();
    ProductDto? GetById(int id);
    ProductItem Add(ProductItem item);
    bool Update(ProductItem item);
    bool Delete(int id);

    List<ProductItem> SearchByName(string name);
    List<ProductItem> GetByCategory(string category);
    List<ProductItem> GetByPriceRange(decimal min, decimal max);
    bool UpdateStock(int id, int delta);
}