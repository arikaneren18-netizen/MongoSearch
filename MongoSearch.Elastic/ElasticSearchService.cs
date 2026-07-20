using Elastic.Clients.Elasticsearch;
using MongoSearch.Models;

namespace MongoSearch.Elastic;

public class ElasticSearchService
{
    private readonly ElasticsearchClient _client;

    public ElasticSearchService(ElasticsearchClient client)
    {
        _client = client;
    }

    public async Task<List<Product>> SearchAsync(
        string searchText,
        int page = 1,
        int pageSize = 50)
    {
        var from = (page - 1) * pageSize;

        var response = await _client.SearchAsync<Product>(search => search
            .Index("products")
            .From(from)
            .Size(pageSize)
            .Query(query => query
                .MultiMatch(multiMatch => multiMatch
                    .Query(searchText)
                    .Fields(new[]
                    {
                        "productName",
                        "brand",
                        "category",
                        "description"
                    })
                )
            )
        );

        if (!response.IsValidResponse)
        {
            Console.WriteLine(
                $"Elasticsearch hatası: {response.DebugInformation}");

            return new List<Product>();
        }

        return response.Documents.ToList();
    }
}