using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;
using RewardsAndRecognitionRepository.Service;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepo _categoryRepo;

        public CategoryController(ICategoryRepo categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // GET: api/category
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeDeleted = false)
        {
            var categories = await _categoryRepo.GetAllAsync(includeDeleted);
            return Ok(categories);
        }

        // GET: api/category/deleted
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeleted()
        {
            var deleted = await _categoryRepo.GetDeletedAsync();
            return Ok(deleted);
        }

        // GET: api/category/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // POST: api/category
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _categoryRepo.AddAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        // PUT: api/category/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Category model)
        {
            if (id != model.Id)
                return BadRequest("Id mismatch.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _categoryRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _categoryRepo.UpdateAsync(model);
            return NoContent();
        }

        // DELETE (soft): api/category/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            var exists = await _categoryRepo.ExistsAsync(id);
            if (!exists)
                return NotFound();

            await _categoryRepo.SoftDeleteAsync(id);
            return NoContent();
        }

        // DELETE hard: api/category/{id}/hard
        [HttpDelete("{id:guid}/hard")]
        public async Task<IActionResult> HardDelete(Guid id)
        {
            var exists = await _categoryRepo.ExistsAsync(id);
            if (!exists)
                return NotFound();

            await _categoryRepo.DeleteAsync(id);
            return NoContent();
        }
    }
}
