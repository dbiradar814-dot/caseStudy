using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Clients;
using Orders.Data;
using Orders.DTOs;
using Orders.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Net;
using System.Text;
using order.clients;


namespace Orders.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrdersDbContext _db;
    private readonly CartClient _cartClient;
    private readonly WalletClient _walletClient;
    private readonly ProfileClient _profileClient;

    private readonly ProductClient _productClient;
    private readonly EmailClient _emailClient;

    public OrderController(OrdersDbContext db, CartClient cartClient, WalletClient walletClient,ProfileClient profileClient,ProductClient productClient,EmailClient emailClient)
    {

        _db = db;
        _cartClient = cartClient;
        _walletClient = walletClient;
        _profileClient=profileClient;
        _productClient=productClient;
        _emailClient=emailClient;


    }
    
    [HttpPost("place")]
    [Authorize(Roles="User")]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto dto)
    {
        var UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var profile = await _profileClient.GetUser(UserId);
        if (profile == null)
            return BadRequest("User profile not found.");

        var address = profile.Addresses?.FirstOrDefault(a => a.AddressId == dto.AddressId);
        if (address == null)
            return BadRequest("Address not found or does not belong to you.");

        var cartItems = await _cartClient.GetUserCart(UserId);
        if (cartItems == null || !cartItems.Any())
            return BadRequest("Cart is empty.");

        decimal total = cartItems.Sum(ci => ci.Price * ci.Quantity);

        var paymentSuccess = await _walletClient.Deduct(UserId, total);
        if (!paymentSuccess)
            return BadRequest("Insufficient balance.");

        foreach (var item in cartItems)
        {
            var reduced = await _productClient.ReduceStockAsync(item.ProductId, item.Quantity);
            if (!reduced)
                return BadRequest($"Failed to reduce stock for product {item.ProductName}");
        }

        var order = new Order
        {
            UserId = UserId,
            CustomerName = User.FindFirst(ClaimTypes.Name)!.Value,
            DeliveryAddress = $"{address.Street}, {address.City}, {address.State}, {address.Country} - {address.Pincode}",
            Items = cartItems.Select(ci => new OrderItem
            {
                ProductName = ci.ProductName,
                Quantity = ci.Quantity,
                Price = ci.Price
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _cartClient.ClearCart(UserId);

        string emailBody = BuildOrderEmail(order);
        await _emailClient.Send(User.FindFirst(ClaimTypes.Email)!.Value, "Order Placed Successfully", emailBody, true);

        return Ok(new { message = "Order placed successfully.", orderId = order.Id, deliveryAddress = order.DeliveryAddress });
    }

    [HttpPost("buy-now")]
    [Authorize(Roles="User")]
    public async Task<IActionResult> BuyNow([FromBody] BuyNowDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var profile = await _profileClient.GetUser(userId);
        if (profile == null) return BadRequest("User profile not found.");

        var address = profile.Addresses?.FirstOrDefault(a => a.AddressId == dto.AddressId);
        if (address == null) return BadRequest("Address not found or does not belong to you.");

        var product = await _productClient.GetProductAsync(dto.ProductId);
        if (product == null) return BadRequest("Product not found.");

        if (product.Stock < dto.Quantity) return BadRequest("Insufficient stock.");

        decimal total = product.Price * dto.Quantity;

        var paymentSuccess = await _walletClient.Deduct(userId, total);
        if (!paymentSuccess) return BadRequest("Insufficient balance.");

        var reduced = await _productClient.ReduceStockAsync(dto.ProductId, dto.Quantity);
        if (!reduced) return BadRequest("Failed to reduce stock.");

        var order = new Order
        {
            UserId = userId,
            CustomerName = User.FindFirst(ClaimTypes.Name)!.Value,
            DeliveryAddress = $"{address.Street}, {address.City}, {address.State}, {address.Country} - {address.Pincode}",
            Items = new List<OrderItem>
            {
                new OrderItem { ProductName = product.Name, Quantity = dto.Quantity, Price = product.Price }
            }
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        string emailBody = BuildOrderEmail(order);
        await _emailClient.Send(User.FindFirst(ClaimTypes.Email)!.Value, "Order Placed Successfully", emailBody, true);

        return Ok(new { message = "Order placed successfully.", orderId = order.Id, deliveryAddress = order.DeliveryAddress });
    }

    [HttpGet]
    [Authorize(Roles="User")]
    public async Task<IActionResult> GetUserOrders()
    {
        var userId=int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var orders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .ToListAsync();

        return Ok(orders);
    }


    [HttpGet("details/{orderId}")]
    [Authorize(Roles="User")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return NotFound();

        return Ok(order);
    }

    private string BuildOrderEmail(Order order)
{
    var itemsHtml = new StringBuilder();

    foreach (var item in order.Items)
    {
        itemsHtml.Append($@"
            <li>
                <strong>{item.ProductName}</strong>
                — Qty: {item.Quantity}, Price: ₹{item.Price}, 
                Total: ₹{item.Price * item.Quantity}
            </li>");
    }

    string html = $@"
    <html>
    <body style='font-family: Arial; font-size: 14px;'>

        <h2>Order Confirmation</h2>

        <p><strong>Dear {order.CustomerName},</strong></p>

        <p>Your order has been successfully placed.</p>

        <p><strong>Order ID:</strong> {order.Id}</p>

        <p><strong>Delivery Address:</strong> {order.DeliveryAddress}</p>

        <h3>Items Ordered:</h3>
        <ul>
            {itemsHtml}
        </ul>

        

    </body>
    </html>";

    return html;
}
}