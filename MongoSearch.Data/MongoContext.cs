using MongoDB.Driver;
using MongoSearch.Models;
namespace MongoSearch.Data;

public class MongoContext
{
private readonly IMongoDatabase _database;
public MongoContext()
{
var client = new MongoClient("mongodb://localhost:27017");
_database = client.GetDatabase("MongoSearchDB");
}
public IMongoCollection<Product> Products =>
    _database.GetCollection<Product>("Products");
}