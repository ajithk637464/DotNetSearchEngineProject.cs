using DotNetSearchEngineProject.cs.Models;
using DotNetSearchEngineProject.cs.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using static Elastic.Esql.InferenceEndpoints;

namespace DotNetSearchEngineProject.cs.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAll();
        Task<Product?> GetById(int id);
        Task<Product> Create(Product product);
        Task<bool> Update(int id, Product product);
        Task<bool> Delete(int id);
    }
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly ElasticService _elastic;

        public ProductService(IProductRepository repo, ElasticService elastic)
        {
            _repo = repo;
            _elastic = elastic;
        }

        public async Task<List<Product>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<Product> Create(Product product)
        {
            var addProduct =  await _repo.Add(product);
            await _elastic.IndexProduct(addProduct);
            return addProduct;
        }

        public async Task<bool> Update(int id, Product product)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return false;

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Price = product.Price;

            await _repo.Update(existing);
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return false;

            await _repo.Delete(id);
            return true;
        }
    }
}
