using Elastic.Clients.Elasticsearch;
using MongoDB.Driver;
using MongoSearch.Data;
using MongoSearch.Models;

const int batchSize = 5000;
const string indexName = "products";

var context = new MongoContext();

var elasticClient = new ElasticsearchClient(
    new Uri("http://localhost:9200")
);

var findOptions = new FindOptions<Product>
{
    BatchSize = batchSize
};

using var cursor = await context.Products.FindAsync(
    FilterDefinition<Product>.Empty,
    findOptions
);

long indexedCount = 0;

while (await cursor.MoveNextAsync())
{
    var products = cursor.Current.ToList();

    if (products.Count == 0)
    {
        continue;
    }

    var bulkResponse = await elasticClient.BulkAsync(b => b
        .Index(indexName)
        .IndexMany(
            products,
            (operation, product) => operation.Id(product.Id)
        )
    );

    if (!bulkResponse.IsValidResponse)
    {
        Console.WriteLine("Toplu indeksleme isteği başarısız oldu.");
        Console.WriteLine(bulkResponse.DebugInformation);
        return;
    }

    if (bulkResponse.Errors)
    {
        Console.WriteLine("Bazı ürünler indekslenirken hata oluştu.");

        foreach (var item in bulkResponse.ItemsWithErrors.Take(10))
        {
            Console.WriteLine(
                $"Ürün ID: {item.Id} - Hata: {item.Error?.Reason}"
            );
        }

        return;
    }

    indexedCount += products.Count;

    Console.WriteLine(
        $"{indexedCount:N0} ürün Elasticsearch'e indekslendi."
    );
}

Console.WriteLine(
    $"İşlem tamamlandı. Toplam {indexedCount:N0} ürün indekslendi."
);
