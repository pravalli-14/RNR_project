using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RewardsAndRecognitionRepository.Interfaces;
using RewardsAndRecognitionRepository.Models;
using RewardsAndRecognitionWebAPI.ViewModels;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepo _userRepo;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(
            IUserRepo userRepo,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userRepo = userRepo;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ------------------------------------------
        // POST: api/user/register
        // ------------------------------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register(User model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newUser = new User
            {
                UserName = model.Email,
                Email = model.Email,
                Name = model.Name,
                TeamId = model.TeamId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(newUser, model.Password!);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Assign role if provided
            if (!string.IsNullOrEmpty(model.SelectedRole))
            {
                if (await _roleManager.RoleExistsAsync(model.SelectedRole))
                {
                    await _userManager.AddToRoleAsync(newUser, model.SelectedRole);
                }
            }

            return Ok(new
            {
                newUser.Id,
                newUser.UserName,
                newUser.Email,
                newUser.TeamId,
                RoleAssigned = model.SelectedRole
            });
        }

        // ------------------------------------------
        // GET: api/user
        // ------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //return Ok(await _userRepo.GetAllAsync());
            var users = await _userRepo.GetAllAsync();

            var userViews = users.Select(u => new UserView
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                TeamName = u.Team?.Name ?? "Not Assigned",
                ManagerName = u.Team?.Manager?.Name ?? "No Manager",
                Role = u.SelectedRole ?? "No Role",
                IsDeleted = u.IsDeleted
            }).ToList();

            return Ok(userViews);
        }

        // ------------------------------------------
        // GET: api/user/active
        // ------------------------------------------
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveUsers()
        {
            //return Ok(await _userRepo.GetActiveUsersAsync());
            //var users = await _userRepo.GetActiveUsersAsync();

            //var userViews = users.Select(async u => new UserView
            //{
            //    Id = u.Id,
            //    Name = u.Name,
            //    Email = u.Email,
            //    TeamName = u.Team?.Name ?? "Not Assigned",
            //    ManagerName = u.Team?.Manager?.Name ?? "No Manager",
            //    Role = u.SelectedRole ?? "No Role",
            //    IsDeleted = u.IsDeleted
            //}).ToList();

            //return Ok(userViews);
            var users = await _userRepo.GetAllAsync();

            var userViews = new List<UserView>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userViews.Add(new UserView
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    TeamName = u.Team?.Name ?? "Not Assigned",
                    ManagerName = u.Team?.Manager?.Name ?? "No Manager",
                    Role = roles.FirstOrDefault() ?? "No Role",
                    IsDeleted = u.IsDeleted
                });
            }

            return Ok(userViews);

        }

        // ------------------------------------------
        // GET: api/user/unassigned
        // ------------------------------------------
        [HttpGet("unassigned")]
        public async Task<IActionResult> GetUnassigned()
        {
            return Ok(await _userRepo.GetUnassignedUsersAsync());
        }

        // ------------------------------------------
        // GET: api/user/{id}
        // ------------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // ------------------------------------------
        // GET: api/user/team/{teamId}
        // ------------------------------------------
        [HttpGet("team/{teamId:guid}")]
        public async Task<IActionResult> GetUsersByTeam(Guid teamId)
        {
            var users = await _userRepo.GetUsersByTeamAsync(teamId);
            return Ok(users);
        }

        // ------------------------------------------
        // PUT: api/user/{id}
        // ------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, User model)
        {
            if (id != model.Id)
                return BadRequest("User ID mismatch.");

            var existing = await _userRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = model.Name;
            existing.TeamId = model.TeamId;
            existing.IsActive = model.IsActive;

            await _userRepo.UpdateAsync(existing);

            return NoContent();
        }

        // ------------------------------------------
        // DELETE soft: api/user/{id}
        // ------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(string id)
        {
            var existing = await _userRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _userRepo.DeleteAsync(id);

            return NoContent();
        }

        // ------------------------------------------
        // GET: api/user/managers
        // ------------------------------------------
        [HttpGet("managers")]
        public async Task<IActionResult> GetManagers()
        {
            return Ok(await _userRepo.GetAllManagersAsync());
        }

        // ------------------------------------------
        // GET: api/user/directors
        // ------------------------------------------
        [HttpGet("directors")]
        public async Task<IActionResult> GetDirectors()
        {
            return Ok(await _userRepo.GetAllDirectorsAsync());
        }

        // ------------------------------------------
        // GET: api/user/leads
        // ------------------------------------------
        [HttpGet("leads")]
        public async Task<IActionResult> GetTeamLeads([FromQuery] string? currentLeadId = null)
        {
            return Ok(await _userRepo.GetLeadsAsync(currentLeadId));
        }
    }
}
