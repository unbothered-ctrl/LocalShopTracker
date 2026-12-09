using LocalShopTracker.Models;
using LocalShopTracker.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace LocalShopTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly MongoDbService _db;
        public ProductsController(MongoDbService db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            await _db.Products.InsertOneAsync(product);
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] string? pincode, [FromQuery] string? search)
        {
            var builder = Builders<Product>.Filter;
            var filter = builder.Gt(p => p.StockQuantity, 0);

            if (!string.IsNullOrEmpty(pincode))
                filter &= builder.Eq(p => p.PinCode, pincode);

            if (!string.IsNullOrEmpty(search))
                filter &= builder.Regex(p => p.ProductName, new MongoDB.Bson.BsonRegularExpression(search, "i"));

            var products = await _db.Products.Find(filter).ToListAsync();
            return Ok(products);
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(string id, [FromBody] int newStock)
        {
            var update = Builders<Product>.Update.Set(p => p.StockQuantity, newStock);
            var result = await _db.Products.UpdateOneAsync(p => p.Id == id, update);
            if (result.MatchedCount == 0) return NotFound("Product not found.");
            return Ok(new { message = "Stock updated", newStock });
        }
    }
}