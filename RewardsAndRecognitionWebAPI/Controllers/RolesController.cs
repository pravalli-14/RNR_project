using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace RewardsAndRecognitionWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {

            private readonly RoleManager<IdentityRole> _roleManager;

            public RolesController(RoleManager<IdentityRole> roleManager)
            {
                _roleManager = roleManager;
            }

            [HttpGet]
            public IActionResult GetRoles()
            {
                var roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return Ok(roles);
            }
    }
}
