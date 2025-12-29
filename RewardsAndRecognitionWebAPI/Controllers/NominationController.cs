using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NominationController : ControllerBase
    {
        private readonly INominationRepo _nominationRepo;

        public NominationController(INominationRepo nominationRepo)
        {
            _nominationRepo = nominationRepo;
        }

        // GET: api/nomination
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeDeleted = false)
        {
            var results = await _nominationRepo.GetAllNominationsAsync(includeDeleted);
            return Ok(results);
        }

        // GET: api/nomination/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var nomination = await _nominationRepo.GetNominationByIdAsync(id);
            return nomination == null ? NotFound() : Ok(nomination);
        }

        // GET: api/nomination/nominator/{userId}
        [HttpGet("nominator/{userId}")]
        public async Task<IActionResult> GetByNominator(string userId)
        {
            var results = await _nominationRepo.GetNominationsByNominatorAsync(userId);
            return Ok(results);
        }

        // GET: api/nomination/nominee/{userId}
        [HttpGet("nominee/{userId}")]
        public async Task<IActionResult> GetByNominee(string userId)
        {
            var results = await _nominationRepo.GetNominationsForNomineeAsync(userId);
            return Ok(results);
        }

        // GET: api/nomination/pending/{approverId}
        [HttpGet("pending/{approverId}")]
        public async Task<IActionResult> GetPending(string approverId)
        {
            var results = await _nominationRepo.GetPendingNominationsForApproverAsync(approverId);
            return Ok(results);
        }

        // POST: api/nomination
        [HttpPost]
        public async Task<IActionResult> Create(Nomination nomination)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            nomination.Status = RewardsAndRecognitionRepository.Enums.NominationStatus.PendingManager;
            nomination.CreatedAt = DateTime.UtcNow;

            await _nominationRepo.AddNominationAsync(nomination);

            return Ok(nomination);
        }

        // PUT: api/nomination/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, Nomination nomination)
        {
            if (id != nomination.Id)
                return BadRequest("Mismatched ID");

            var existing = await _nominationRepo.GetNominationByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _nominationRepo.UpdateNominationAsync(nomination);
            return NoContent();
        }

        // DELETE soft: api/nomination/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            await _nominationRepo.SoftDeleteNominationAsync(id);
            return NoContent();
        }
    }
}
