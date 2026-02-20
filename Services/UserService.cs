namespace Imis.Services
{
    using System.Linq;
    using System.Security.Claims;
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class UserService
    {
        private readonly UserManager<IdentityUser> _userManager;

        private readonly MyDbContext _context;

        private readonly SignInManager<IdentityUser> _signInManager;

        public UserService(
            UserManager<IdentityUser> userManager, 
            MyDbContext context, 
            SignInManager<IdentityUser> signInManager
        )
        {
            _userManager = userManager;
            _context = context;
            _signInManager = signInManager;
        }

        public async Task<ServiceResult<UserDto>> GetCurrentUserAsync(ClaimsPrincipal principal)
        {
            try
            {
                var user = await _userManager.GetUserAsync(principal);

                if (user == null)
                {
                    return ServiceResult<UserDto>
                        .Failure("User not found.");
                }

                var roles = await _userManager.GetRolesAsync(user);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    Username = user.UserName ?? string.Empty,
                    Roles = roles.ToList()
                };

                if (roles.Contains("Doctor"))
                {
                    var doctor = await _context.Doctors
                        .Where(doctor => doctor.UserId == user.Id)
                        .Select(doctor => new
                        {
                            Id = doctor.Id,
                            FullName = doctor.FirstName + " " + doctor.LastName
                        })
                        .FirstOrDefaultAsync();

                    if (doctor != null)
                    {
                        userDto.DoctorId = doctor.Id;
                        userDto.FullName = doctor.FullName;
                    }
                }

                else if (roles.Contains("Patient"))
                {
                    var patient = await _context.Patients
                        .Where(patient => patient.UserId == user.Id)
                        .Select(patient => new
                        {
                            Id = patient.Id,
                            FullName = patient.FirstName + " " + patient.LastName
                        })
                        .FirstOrDefaultAsync();

                    if (patient != null)
                    {
                        userDto.PatientId = patient.Id;
                        userDto.FullName = patient.FullName;
                    }
                }

                return ServiceResult<UserDto>
                    .Ok(userDto, "User retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<UserDto>
                    .Failure("An error occurred while retrieving the user.");
            }
        }

        public async Task<ServiceResult> UpdateEmailAsync(string id, string newEmail)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return ServiceResult
                        .Failure("User not found.");
                }

                if (user.Email == newEmail)
                {
                    return ServiceResult
                        .Failure("The new email is the same as the current email.");
                }

                var existingUser = await _userManager.FindByEmailAsync(newEmail);

                if (existingUser != null && existingUser.Id != id)
                {
                    return ServiceResult
                        .Failure("The email is already in use by another user.");
                }

                var setEmailResult = await _userManager.SetEmailAsync(user, newEmail);

                if (!setEmailResult.Succeeded)
                {
                    return ServiceResult
                        .Failure("Failed to update email.");
                }

                var setUserNameResult = await _userManager.SetUserNameAsync(user, newEmail);

                if (!setUserNameResult.Succeeded)
                {
                    return ServiceResult
                        .Failure("Failed to update username.");
                }

                return ServiceResult
                    .Ok("Email updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while updating the email.");
            }
        }

        public async Task<ServiceResult<IdentityResult>> ChangePasswordAsync(IdentityUser user, string oldPassword, string newPassword)
        {
            try
            {
                if (user == null)
                {
                    return ServiceResult<IdentityResult>
                        .Failure("User not found.");
                }

                var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                }

                return ServiceResult<IdentityResult>
                    .Ok(result, result.Succeeded ? "Password changed successfully." : "Failed to change password.");
            }
            catch (Exception)
            {
                return ServiceResult<IdentityResult>
                    .Failure("An error occurred while changing the password.");
            }
        }

        public async Task<ServiceResult<UserDto>> CreateUserByEmailAsync(NewUserByEmailDto newUserByEmailDto)
        {
            try
            {
                var existingUser = await _userManager.FindByEmailAsync(newUserByEmailDto.Email);

                if (existingUser != null)
                {
                    return ServiceResult<UserDto>
                        .Failure($"User with email '{newUserByEmailDto.Email}' already exists.");
                }

                var user = new IdentityUser
                {
                    UserName = newUserByEmailDto.Email,
                    Email = newUserByEmailDto.Email,
                    EmailConfirmed = true
                };

                var emailPrefix = newUserByEmailDto.Email.Split('@')[0];
                string password = $"U{emailPrefix}1234$";

                var result = await _userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return ServiceResult<UserDto>
                        .Failure($"Failed to create user: {errors}");
                }

                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    return ServiceResult<UserDto>
                        .Failure("User account created, but failed to assign the 'User' role.");
                }

                var userDto = new UserDto
                {
                    Email = user.Email,
                    Username = user.UserName,
                    Roles = new List<string> { "User" }
                };

                return ServiceResult<UserDto>
                    .Ok(userDto, $"User account for '{user.Email}' has been created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<UserDto>
                    .Failure("An unexpected error occurred during user creation.");
            }
        }

        public async Task<ServiceResult<AdminDashboardDto>> GetAdminDashboardDataAsync()
        {
            try
            {
                var users = await _userManager.Users
                    .Where(user => user.LockoutEnd == null)
                    .Take(3)
                    .ToListAsync();

                if (users == null || users.Count == 0)
                {
                    return ServiceResult<AdminDashboardDto>
                        .Failure("No active users found.");
                }

                var roles = await _context.Roles.Select(r => r.Name).ToListAsync();

                if (roles == null || roles.Count == 0)
                {
                    return ServiceResult<AdminDashboardDto>
                        .Failure("No roles found.");
                }

                var usersList = new List<UserDto>();

                foreach (var user in users)
                {
                    var userRoles = await _userManager.GetRolesAsync(user);

                    usersList.Add(new UserDto
                    {
                        Username = user.UserName ?? string.Empty,
                        Email = user.Email ?? string.Empty,
                        Roles = userRoles.ToList()
                    });
                }

                var dashboardData = new AdminDashboardDto
                {
                    Users = await _userManager.Users.Where(user => user.LockoutEnd == null).CountAsync(),
                    Doctors = await _context.Doctors.Where(doctor => doctor.IsActive).CountAsync(),
                    Patients = await _context.Patients.Where(patient => patient.IsActive).CountAsync(),
                    Departments = await _context.Departments.Where(department => department.IsActive).CountAsync(),
                    UsersList = usersList,
                    RolesList = roles
                };

                return ServiceResult<AdminDashboardDto>
                    .Ok(dashboardData, "Admin dashboard data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AdminDashboardDto>
                    .Failure("An error occurred while retrieving admin dashboard data.");
            }
        }

        public async Task<ServiceResult<PagedResult<UserSummaryDto>>> GetAllUsersAsync(UserQueryParameters parameters)
        {
            try
            {
                var query = _userManager.Users
                    .Where(user => user.LockoutEnd == null);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(u => u.Email.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(parameters.Role))
                {
                    query = query.Where(user => _context.UserRoles
                        .Any(userRole => userRole.UserId == user.Id &&
                                   _context.Roles.Any(role => role.Id == userRole.RoleId && role.Name == parameters.Role)));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "email" => isDesc ? query.OrderByDescending(user => user.Email) :
                            query.OrderBy(user => user.Email),
                        _ => query.OrderBy(user => user.Email)
                    };
                }
                else
                {
                    query = query.OrderBy(user => user.Email);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(user => new UserSummaryDto
                    {
                        Id = user.Id,
                        Email = user.Email ?? string.Empty,
                        Roles = _context.UserRoles
                            .Where(userRole => userRole.UserId == user.Id)
                            .Join(_context.Roles, userRole => userRole.RoleId,
                            role => role.Id, (userRole, role) => role.Name ?? string.Empty)
                            .ToList()
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<UserSummaryDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<UserSummaryDto>>
                    .Ok(pagedResult, "Users retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<UserSummaryDto>>
                    .Failure("An error occurred while retrieving users.");
            }
        }
    }
}
