using MongoSearch.Data;
using Bogus;
using MongoSearch.Models;

var faker = new Faker<Product>()
    .RuleFor(p => p.ProductName, f => f.Commerce.ProductName())
    .RuleFor(p => p.Brand, f => f.Company.CompanyName())
    .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
    .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
    .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price()));

var products = faker.Generate(100000);

//Console.WriteLine($"Ürün Adı: {product.ProductName}");
//Console.WriteLine($"Marka: {product.Brand}");
//Console.WriteLine($"Kategori: {product.Category}");
//Console.WriteLine($"Açıklama: {product.Description}");
//Console.WriteLine($"Fiyat: {product.Price}");
Console.WriteLine("100.000 ürün başarıyla MongoDB'ye eklendi.");
var context = new MongoContext();

context.Products.InsertMany(products);