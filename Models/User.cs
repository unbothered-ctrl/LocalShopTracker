using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LocalShopTracker.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public string PinCode { get; set; } = string.Empty;
    }
}