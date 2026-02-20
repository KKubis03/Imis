using System.ComponentModel.DataAnnotations;
using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Imis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ImisController
    {
        private readonly UserService _userService;

        private readonly UserManager<IdentityUser> _userManager;

        private readonly MyDbContext _context;

        public UsersController(
            UserManager<IdentityUser> userManager, 
            UserService userService, 
            MyDbContext context) : base(context)
        {
            _userManager = userManager;
            _userService = userService;
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResponse<IdentityResult>>> ChangePassword([FromBody] ChangePasswordDto model)
        {
            var user = await _userManager.GetUserAsync(User);

            var result = await _userService.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            return HandleResult(result);
        }

        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetMe()
        {
            var user = await _userService.GetCurrentUserAsync(User);

            return HandleResult(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUserByEmail([FromBody] NewUserByEmailDto newUserByEmailDto)
        {
            var result = await _userService.CreateUserByEmailAsync(newUserByEmailDto);

            return HandleResult(result);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<UserSummaryDto>>>> GetAllUsers([FromQuery] UserQueryParameters parameters)
        {
            var result = await _userService.GetAllUsersAsync(parameters);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateEmail(string id, [EmailAddress]string newEmail)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (id != currentIdentityUserId && !User.IsInRole("Admin"))
            {
                return StatusCode(403, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Access denied: You can only update your own email."
                });
            }

            var result = await _userService.UpdateEmailAsync(id, newEmail);

            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound(new { message = $"User with id:{id} not found." });
            }
            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new
            {
                Id = user.Id,
                Email = user.Email,
                Roles = roles,
            });
        }
    }
}
