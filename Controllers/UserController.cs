using System.ComponentModel.DataAnnotations;
using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Imis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly UserService _userService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly MyDbContext _context;
        public UserController(
            UserManager<IdentityUser> userManager, 
            UserService userService, 
            MyDbContext context)
        {
            _userManager = userManager;
            _userService = userService;
            _context = context;
        }
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("User not found");
            }

            var result = await _userService.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(new { message = "Password changed successfully" });
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Doctor"))
            {
                var doctor = await _context.Doctors
                    .Where(d => d.UserId == user.Id)
                    .Select(d => new
                    {
                        Id = d.Id,
                        FullName = d.FirstName + " " + d.LastName
                    })
                    .FirstOrDefaultAsync();

                return Ok(new
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = roles,
                    DoctorId = doctor.Id,
                    Fullname = doctor.FullName
                });
            }

            if (roles.Contains("Patient"))
            {
                var patient = await _context.Patients
                    .Where(d => d.UserId == user.Id)
                    .Select(d => new
                    {
                        Id = d.Id,
                        FullName = d.FirstName + " " + d.LastName
                    })
                    .FirstOrDefaultAsync();
                return Ok(new
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = roles,
                    PatientId = patient.Id,
                    Fullname = patient.FullName
                });
            }

            return Ok(new
            {
                Id = user.Id,
                Email = user.Email,
                Roles = roles,
            });
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            var userList = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userList.Add(new
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = roles,
                });
            }

            return Ok(userList);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmail(string id, [EmailAddress]string newEmail)
        {
            // 1. Znajdź użytkownika
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound("User not found");

            // 2. Sprawdź czy nowy email jest taki sam jak obecny
            if (user.Email == newEmail) return BadRequest("New email is the same as current email.");

            // 3. Sprawdź czy email jest wolny
            var existingUser = await _userManager.FindByEmailAsync(newEmail);
            if (existingUser != null && existingUser.Id != id)
            {
                return BadRequest("Email is already taken by another user.");
            }

            // 4. Aktualizacja Emaila i UserName (z normalizacją)
            var setEmailResult = await _userManager.SetEmailAsync(user, newEmail);
            if (!setEmailResult.Succeeded) return BadRequest(setEmailResult.Errors);

            var setUserNameResult = await _userManager.SetUserNameAsync(user, newEmail);
            if (!setUserNameResult.Succeeded) return BadRequest(setUserNameResult.Errors);

            return Ok(new { message = "User email and username updated successfully. Please confirm your new email." });
        }
        [HttpGet]
        public async Task<IActionResult> GetUserById(string id)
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
