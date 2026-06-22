using Microsoft.AspNetCore.Mvc;
using Product.Models;
using Product.Services;
using Product.Data;
using product.Dtos;
using System.Security.Claims;


using Microsoft.AspNetCore.Authorization;


namespace Product.Controllers;

[ApiController]
[Route("api/product")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
     private readonly ProductDbContext _db;

    public ProductsController(IProductService service,ProductDbContext db)
    {
        _service = service;
        _db=db;
    }
    

    
    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public IActionResult GetById(int id)
    {
        var item = _service.GetById(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles="Admin")]
    public IActionResult Create([FromBody] ProductItem item)
    {
        var created = _service.Create(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles="Admin")]
    public IActionResult Update(int id, [FromBody] ProductItem item)
    {
        var ok = _service.Update(id, item);
        return ok ? Ok("Updated") : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles="Admin")]
    public IActionResult Delete(int id)
    {
        var ok = _service.Delete(id);
        return ok ? Ok("Deleted") : NotFound();
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public IActionResult SearchByName([FromQuery] string q)
        => Ok(_service.SearchByName(q ?? string.Empty));

    [HttpGet("category/{category}")]
    [AllowAnonymous]
    public IActionResult GetByCategory(string category)
        => Ok(_service.GetByCategory(category));

    [HttpGet("price-range")]
    [AllowAnonymous]
    public IActionResult GetByPriceRange([FromQuery] decimal min, [FromQuery] decimal max)
        => Ok(_service.GetByPriceRange(min, max));

    [HttpPatch("{id:int}/stock")]
    [Authorize(Roles="Admin")]
    public IActionResult UpdateStock(int id, [FromQuery] int delta)
    {
        var ok = _service.UpdateStock(id, delta);
        return ok ? Ok("Stock updated") : BadRequest("Invalid stock operation or product not found.");
    }

    [HttpPost("{productId}/reduce-stock")]
    [Authorize(Roles="User")]
public async Task<IActionResult> ReduceStock(int productId, [FromBody] ReduceStockDto dto)
{
    var product = await _db.Products.FindAsync(productId);
    if (product == null)
        return NotFound("Product not found");

    if (product.Stock < dto.Quantity)
        return BadRequest("Insufficient stock");

    product.Stock -= dto.Quantity;
    await _db.SaveChangesAsync();

    return Ok(new { product.Id, product.Stock });
}
}