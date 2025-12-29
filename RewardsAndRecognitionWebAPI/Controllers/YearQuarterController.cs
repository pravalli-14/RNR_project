using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YearQuarterController : ControllerBase
    {
        private readonly IYearQuarterRepo _yearQuarterRepo;

        public YearQuarterController(IYearQuarterRepo yearQuarterRepo)
        {
            _yearQuarterRepo = yearQuarterRepo;
        }

        // GET: api/yearquarter
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _yearQuarterRepo.GetAllAsync());
        }

        // GET: api/yearquarter/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            return Ok(await _yearQuarterRepo.GetActiveAsync());
        }

        // GET: api/yearquarter/deleted
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeleted()
        {
            return Ok(await _yearQuarterRepo.GetDeletedAsync());
        }

        // GET: api/yearquarter/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var yq = await _yearQuarterRepo.GetByIdAsync(id);
            return yq == null ? NotFound() : Ok(yq);
        }

        // POST: api/yearquarter
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]YearQuarter yq)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _yearQuarterRepo.AddAsync(yq);
            return Ok(yq);
        }

        // PUT: api/yearquarter/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, YearQuarter yq)
        {
            if (id != yq.Id)
                return BadRequest("Mismatched ID");

            var existing = await _yearQuarterRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _yearQuarterRepo.UpdateAsync(yq);
            return NoContent();
        }

        // DELETE soft: api/yearquarter/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            await _yearQuarterRepo.SoftDeleteAsync(id);
            return NoContent();
        }

        // POST restore: api/yearquarter/{id}/restore
        [HttpPost("{id:guid}/restore")]
        public async Task<IActionResult> Restore(Guid id)
        {
            await _yearQuarterRepo.RestoreAsync(id);
            return NoContent();
        }
    }
}
