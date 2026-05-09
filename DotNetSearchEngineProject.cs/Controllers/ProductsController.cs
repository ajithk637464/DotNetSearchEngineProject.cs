using DotNetSearchEngineProject.cs.Models;
using DotNetSearchEngineProject.cs.Services;
using Microsoft.AspNetCore.Mvc;
using static Elastic.Esql.InferenceEndpoints;

namespace DotNetSearchEngineProject.cs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ElasticService _elasticService;


        public ProductsController(IProductService service, ElasticService elasticService)
        {
            _service = service;
            _elasticService = elasticService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _service.GetById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var created = await _service.Create(product);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            var updated = await _service.Update(id, product);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        [HttpGet("elastic")]
        public async Task<IActionResult> GetAllFromElastic()
        {
            var data = await _elasticService.GetAll();
            return Ok(data);
        }

        // GET: api/products/search?q=laptop
        [HttpGet("search")]
        public async Task<IActionResult> Search(string q)
        {
            var result = await _elasticService.Search(q);
            return Ok(result);
        }
    }
}
