using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamRepo _teamRepo;
        private readonly IUserRepo _userRepo;

        public TeamController(ITeamRepo teamRepo, IUserRepo userRepo)
        {
            _teamRepo = teamRepo;
            _userRepo = userRepo;
        }

        // GET: api/team
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeDeleted = false)
        {
            var teams = await _teamRepo.GetAllAsync(includeDeleted);
            return Ok(teams);
        }

        // GET: api/team/deleted
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeleted()
        {
            return Ok(await _teamRepo.GetDeletedAsync());
        }

        // GET: api/team/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var team = await _teamRepo.GetByIdAsync(id);
            if (team == null)
                return NotFound();

            return Ok(team);
        }

        // POST: api/team
        [HttpPost]
        public async Task<IActionResult> Create(Team team)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate FK Users
            if (await _userRepo.GetByIdAsync(team.TeamLeadId) == null)
                return BadRequest("Invalid TeamLeadId.");

            if (await _userRepo.GetByIdAsync(team.ManagerId) == null)
                return BadRequest("Invalid ManagerId.");

            if (await _userRepo.GetByIdAsync(team.DirectorId) == null)
                return BadRequest("Invalid DirectorId.");

            await _teamRepo.AddAsync(team);
            return Ok(team);
        }

        // PUT: api/team/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, Team updatedTeam)
        {
            if (id != updatedTeam.Id)
                return BadRequest("Team ID mismatch.");

            var existing = await _teamRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Validate FK Users
            if (await _userRepo.GetByIdAsync(updatedTeam.TeamLeadId) == null)
                return BadRequest("Invalid TeamLeadId.");

            if (await _userRepo.GetByIdAsync(updatedTeam.ManagerId) == null)
                return BadRequest("Invalid ManagerId.");

            if (await _userRepo.GetByIdAsync(updatedTeam.DirectorId) == null)
                return BadRequest("Invalid DirectorId.");

            await _teamRepo.UpdateAsync(updatedTeam);
            return NoContent();
        }

        // DELETE soft: api/team/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            var team = await _teamRepo.GetByIdAsync(id);
            if (team == null)
                return NotFound();

            await _teamRepo.SoftDeleteAsync(id);
            return NoContent();
        }

        // DELETE hard: api/team/{id}/hard
        [HttpDelete("{id:guid}/hard")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var team = await _teamRepo.GetByIdAsync(id);
            if (team == null)
                return NotFound();

            await _teamRepo.DeleteAsync(team);
            return NoContent();
        }
    }
}
