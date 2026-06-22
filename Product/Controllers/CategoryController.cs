using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Product.Data;
using Product.Models;

namespace Product.Controllers;

[ApiController]
[Route("api/category")]
public class CategoryController : ControllerBase
{
    private readonly ProductDbContext _db;

    public CategoryController(ProductDbContext db) => _db = db;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Categories.AsNoTracking().ToListAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == category.Name))
            return Conflict(new { message = "Category already exists." });

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Category category)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Name = category.Name;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing == null) return NotFound();
        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id && p.IsActive);
        if (hasProducts)
            return BadRequest(new { message = "Cannot delete category with active products." });
        _db.Categories.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
