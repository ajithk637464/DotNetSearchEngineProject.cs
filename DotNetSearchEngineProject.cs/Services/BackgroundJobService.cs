using DotNetSearchEngineProject.cs.Repositories;

namespace DotNetSearchEngineProject.cs.Services
{
    public interface IBackgroundJobService
    {
        Task IndexAllProducts();
    }
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IProductRepository _repo;
        private readonly ElasticService _elastic;

        public BackgroundJobService(IProductRepository repo, ElasticService elastic)
        {
            _repo = repo;
            _elastic = elastic;
        }

        public async Task IndexAllProducts()
        {
            var products = await _repo.GetAll();

            foreach (var product in products)
            {
                await _elastic.IndexProduct(product);
            }
        }
    }
}
