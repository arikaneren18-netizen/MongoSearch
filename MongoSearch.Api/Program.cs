using Elastic.Clients.Elasticsearch;
using MongoSearch.Elastic;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(sp =>
{
    var settings = new ElasticsearchClientSettings(
        new Uri("http://localhost:9200")
    );

    return new ElasticsearchClient(settings);
});

builder.Services.AddSingleton<ElasticSearchService>();

var app = builder.Build();

app.MapGet(
    "/search",
    async (
        ElasticSearchService elasticSearchService,
        string text,
        int? page,
        int? pageSize) =>
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Results.BadRequest(
                "Arama metni boş bırakılamaz.");
        }

        var currentPage = page ?? 1;
        var currentPageSize = pageSize ?? 50;

        if (currentPage < 1)
        {
            currentPage = 1;
        }

        if (currentPageSize < 1 || currentPageSize > 100)
        {
            currentPageSize = 50;
        }

        var products = await elasticSearchService.SearchAsync(
            text,
            currentPage,
            currentPageSize);

        return Results.Ok(products);
    });

app.Run();