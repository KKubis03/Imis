using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles.ToList();
            return Ok(roles);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRole([FromBody] string roleName)
        {
            if (string.IsNullOrEmpty(roleName)) return BadRequest("Nazwa roli nie może być pusta");

            var roleExist = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded) return Ok($"Rola {roleName} została utworzona");
                return BadRequest(result.Errors);
            }
            return Conflict("Rola już istnieje");
        }

        [HttpPost("add-to-role")]
        public async Task<IActionResult> AddToRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("Nie znaleziono użytkownika");

            var result = await _userManager.AddToRoleAsync(user, roleName);
            if (result.Succeeded) return Ok($"Użytkownik {email} ma teraz rolę {roleName}");

            return BadRequest(result.Errors);
        }

        [HttpPost("remove-from-role")]
        public async Task<IActionResult> RemoveFromRole(string email, string roleName)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("Nie znaleziono użytkownika");

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            if (result.Succeeded) return Ok($"Rola {roleName} została odebrana użytkownikowi {email}");

            return BadRequest(result.Errors);
        }
    }
}
