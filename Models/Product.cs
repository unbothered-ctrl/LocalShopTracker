using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LocalShopTracker.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}