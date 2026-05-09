using DotNetSearchEngineProject.cs.Models;
using Elastic.Clients.Elasticsearch;

namespace DotNetSearchEngineProject.cs.Services
{
    public class ElasticService
    {
        private readonly ElasticsearchClient _client;


        public ElasticService(ElasticsearchClient client)
        {
            _client = client;
            
        }

        public async Task IndexProduct(Product product)
        {
            var response = await _client.IndexAsync(product);

            if (!response.IsValidResponse)
            {
                throw new Exception("Failed to index document");
            }
        }
        public async Task<List<Product>> GetAll()
        {
            var response = await _client.SearchAsync<Product>(s => s
                .Size(1000)
                .Query(q => q.MatchAll())
            );

            if (!response.IsValidResponse)
                throw new Exception("Failed to fetch data from Elasticsearch");

            return response.Documents.ToList();
        }

        public async Task<List<Product>> Search(string keyword)
        {
            var response = await _client.SearchAsync<Product>(s => s
                .Query(q => q
                    .MultiMatch(m => m
                        .Fields(new[] { "name", "category" })
                        .Query(keyword)
                    )
                )
            );

            if (!response.IsValidResponse)
                throw new Exception("Search failed");

            return response.Documents.ToList();
        }
    }
}
