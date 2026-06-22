using System.Text.Json.Serialization;
namespace Product.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    [JsonIgnore]
    public ICollection<ProductItem> Products { get; set; } = new List<ProductItem>();
}
