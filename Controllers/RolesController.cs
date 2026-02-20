using Imis.Data.Models;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.QueryParameters;
using Imis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RolesController : ImisController
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        private readonly UserManager<IdentityUser> _userManager;

        protected readonly RoleService _roleService;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, RoleService roleService, MyDbContext context) : base(context)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _roleService = roleService;
        }

        [HttpGet("list")]
        public async Task<ActionResult<ApiResponse<List<SelectRoleDto>>>> GetRolesList()
        {
            var roles = await _roleService.GetRolesListAsync();

            return HandleResult(roles);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<IdentityRole>>>> GetRoles([FromQuery] PagedQueryParameters query)
        {
            var roles = await _roleService.GetRolesAsync(query);

            return HandleResult(roles);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<object>>> CreateRole([FromQuery] string roleName)
        {
            var result = await _roleService.CreateRoleAsync(roleName);

            return HandleResult(result);
        }

        [HttpPost("add-to-role")]
        public async Task<ActionResult<ApiResponse<object>>> AddToRole(string email, string roleName)
        {
            var result = await _roleService.AddToRoleAsync(email, roleName);

            return HandleResult(result);
        }

        [HttpPost("remove-from-role")]
        public async Task<ActionResult<ApiResponse<object>>> RemoveFromRole(string email, string roleName)
        {
            var result = await _roleService.RemoveFromRoleAsync(email, roleName);

            return HandleResult(result);
        }
    }
}
