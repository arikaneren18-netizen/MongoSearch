using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoSearch.Models;
public class Product
{
[BsonId]
[BsonRepresentation(BsonType.ObjectId)]
public string Id { get; set; } = null!;

public string ProductName { get; set; } = null!;
public string Brand { get; set; } = null!;
public string Category { get; set; } = null!;
public string Description { get; set; } = null!;
public decimal Price { get; set; }
}
