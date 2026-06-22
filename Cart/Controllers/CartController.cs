using Microsoft.AspNetCore.Mvc;
using Cart.Services;
using Cart.Models;
using CartServ.Clients;
using Microsoft.AspNetCore.Authorization;
using CartServ.DTOs;
using Cart.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Security.Claims;



namespace Cart.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;
    private readonly ProductClient _productClient;

    private readonly CartDbContext _db;

    public CartController(ICartService service,ProductClient productClient,CartDbContext db){
        _service = service;
        _productClient=productClient;
        _db=db;
        
    }

    [HttpGet("user/{userId:int}")]
    [Authorize(Roles="User")]
    public IActionResult GetAllItems(int userId)
    {
        
        var item=_db.Carts.Include(n=>n.Items).FirstOrDefault(n=>n.UserId==userId);
        List<CartItemDto> res=new List<CartItemDto>();
        foreach(var j in item.Items)
        {
            res.Add(new CartItemDto
            {
                ItemId=j.Id,
                ProductId=j.ProductId,
                ProductName=j.ProductName,
                Price=j.Price,
                Quantity=j.Quantity
            });
        }
        return Ok(res);
    }

    
    [Authorize(Roles="User")]
[HttpPost("add")]
public async Task<IActionResult> AddToCart(AddCartDto dto)
{
    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var product = await _productClient.GetProductAsync(dto.ProductId);
    if (product == null)
        return BadRequest("Product does not exist");

    _service.AddItem(userId, dto.ProductId, product.Name, product.Price, dto.Quantity);
    return Ok("Item added to cart");
}


    [HttpPut("items/{itemId:int}")]
    [Authorize(Roles="User")]
    public IActionResult UpdateItemQuantity(int itemId, [FromBody] UpdateQtyRequest req)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var cart = _service.UpdateItemQuantity(userId, itemId, req.NewQuantity);
        return Ok(cart);
    }

    [HttpDelete("items/{itemId:int}")]
    [Authorize(Roles="User")]
    public IActionResult RemoveItem(int itemId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var ok = _service.RemoveItem(userId, itemId);
        return ok ? Ok("Item removed") : NotFound("Cart/Item not found");
    }

    [HttpDelete("clear/{userId:int}")]
    [Authorize(Roles="User")]
    public IActionResult Clear(int userId)
    {
        var ok = _service.Clear(userId);
        return ok ? Ok("Cart cleared") : NotFound("Cart not found");
    }
}

public record AddItemRequest(int ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record UpdateQtyRequest(int NewQuantity);