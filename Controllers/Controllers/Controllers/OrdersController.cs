using LocalShopTracker.Models;
using LocalShopTracker.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace LocalShopTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly MongoDbService _db;
        public OrdersController(MongoDbService db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] Order orderReq)
        {
            if (string.IsNullOrWhiteSpace(orderReq.ProductId) || orderReq.ProductId.Length != 24 || orderReq.Quantity <= 0)
                return BadRequest("Valid 24-character ProductId and positive Quantity are required.");

            var filter = Builders<Product>.Filter.And(
                Builders<Product>.Filter.Eq(p => p.Id, orderReq.ProductId),
                Builders<Product>.Filter.Gte(p => p.StockQuantity, orderReq.Quantity)
            );

            var update = Builders<Product>.Update.Inc(p => p.StockQuantity, -orderReq.Quantity);
            var updatedProduct = await _db.Products.FindOneAndUpdateAsync(filter, update);

            if (updatedProduct == null)
                return BadRequest("Insufficient stock or product not found.");

            orderReq.ProductName = updatedProduct.ProductName;
            orderReq.ShopName = updatedProduct.ShopName;
            orderReq.TotalPrice = updatedProduct.Price * orderReq.Quantity;
            orderReq.Status = "Pending";
            orderReq.CreatedAt = DateTime.UtcNow;

            await _db.Orders.InsertOneAsync(orderReq);
            return Ok(orderReq);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _db.Orders.Find(_ => true).SortByDescending(o => o.CreatedAt).ToListAsync();
            return Ok(orders);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length != 24 || string.IsNullOrWhiteSpace(status))
                return BadRequest("Valid 24-character Order ID and Status are required.");

            var update = Builders<Order>.Update.Set(o => o.Status, status);
            var result = await _db.Orders.UpdateOneAsync(o => o.Id == id, update);
            if (result.MatchedCount == 0) return NotFound("Order not found.");
            return Ok(new { message = "Order status updated", status });
        }
    }
}