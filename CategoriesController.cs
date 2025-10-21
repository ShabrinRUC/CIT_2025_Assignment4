
using Microsoft.AspNetCore.Mvc;
using Assignment4.DataServiceLayer;
using Assignment4.DataServiceLayer.Models;
using System.Linq;

namespace Assignment4.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly DataService _service;

        public CategoriesController(DataService service)
        {
            _service = service;
        }

        // GET: api/categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _service.GetCategories();
            return Ok(categories);
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var category = _service.GetCategory(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public IActionResult Create([FromBody] Category category)
        {
            var created = _service.CreateCategory(category.Name, category.Description);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT: api/categories/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category category)
        {
            var updated = _service.UpdateCategory(id, category.Name, category.Description);
            if (!updated)
                return NotFound();
            return Ok();
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.DeleteCategory(id);
            if (!deleted)
                return NotFound();
            return Ok();
        }
    }
}

