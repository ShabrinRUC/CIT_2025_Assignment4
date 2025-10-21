
using Microsoft.AspNetCore.Mvc;
using Assignment4.DataServiceLayer;

namespace Assignment4.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly DataService _service;

        public ProductsController(DataService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _service.GetProduct(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet("category/{id}")]
        public IActionResult GetProductsByCategory(int id)
        {
            var products = _service.GetProductByCategory(id);
            if (products == null || !products.Any()) return NotFound();
            return Ok(products);
        }

        [HttpGet]
        public IActionResult GetProductsByName([FromQuery] string name)
        {
            var products = _service.GetProductByName(name);
            if (products == null || !products.Any()) return NotFound();
            return Ok(products);
        }
    }
}