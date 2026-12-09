using LocalShopTracker.Models;
using MongoDB.Driver;

namespace LocalShopTracker.Services
{
    public class MongoDbService
    {
        public IMongoCollection<User> Users { get; }
        public IMongoCollection<Product> Products { get; }
        public IMongoCollection<Order> Orders { get; }

        public MongoDbService(IConfiguration config)
        {
            var connectionString = config["MongoDbSettings:ConnectionString"];
            var databaseName = config["MongoDbSettings:DatabaseName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            Users = database.GetCollection<User>("Users");
            Products = database.GetCollection<Product>("Products");
            Orders = database.GetCollection<Order>("Orders");
        }
    }
}