namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class RoleService
    {
        protected readonly RoleManager<IdentityRole> _roleManager;

        protected readonly UserManager<IdentityUser> _userManager;

        protected readonly MyDbContext _context;


        public RoleService(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, MyDbContext context)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
        }

        public async Task<ServiceResult> CreateRoleAsync(string roleName)
        {
            try
            {
                if (string.IsNullOrEmpty(roleName))
                {
                    return ServiceResult
                        .Failure("Role name cannot be empty.");
                }

                var roleExist = await _roleManager.RoleExistsAsync(roleName);

                if (roleExist)
                {
                    return ServiceResult
                        .Failure("Role already exists.");
                }

                var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

                if (result.Succeeded)
                {
                    return ServiceResult
                        .Ok("Role created successfully.");
                }

                return ServiceResult
                    .Failure("Failed to create role.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while creating the role.");
            }
        }

        public async Task<ServiceResult> AddToRoleAsync(string email, string roleName)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    return ServiceResult
                        .Failure("User not found.");
                }

                if (roleName.Equals("Doctor", StringComparison.OrdinalIgnoreCase))
                {
                    var doctorExists = await _context.Doctors.AnyAsync(doctor => doctor.UserId == user.Id);

                    if (!doctorExists)
                    {
                        return ServiceResult
                            .Failure("User must be a doctor to be assigned the Doctor role.");
                    }
                }
                else if (roleName.Equals("Patient", StringComparison.OrdinalIgnoreCase))
                {
                    var patientExists = await _context.Patients.AnyAsync(patient => patient.UserId == user.Id);

                    if (!patientExists)
                    {
                        return ServiceResult
                            .Failure("User must be a patient to be assigned the Patient role.");
                    }
                }

                var result = await _userManager.AddToRoleAsync(user, roleName);

                if (result.Succeeded)
                {
                    return ServiceResult
                        .Ok("User added to role successfully.");
                }

                return ServiceResult
                    .Failure("Failed to add user to role.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while adding the user to the role.");
            }
        }

        public async Task<ServiceResult> RemoveFromRoleAsync(string email, string roleName)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);

                if (user == null)
                {
                    return ServiceResult
                        .Failure("User not found.");
                }

                var result = await _userManager.RemoveFromRoleAsync(user, roleName);

                if (result.Succeeded)
                {
                    return ServiceResult
                        .Ok("User removed from role successfully.");
                }

                return ServiceResult
                    .Failure("Failed to remove user from role.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while removing the user from the role.");
            }
        }

        public async Task<ServiceResult<PagedResult<IdentityRole>>> GetRolesAsync(PagedQueryParameters query)
        {
            try
            {
                var rolesQuery = _roleManager.Roles.AsQueryable();

                if (!string.IsNullOrWhiteSpace(query.Search))
                {
                    var search = query.Search.ToLower();
                    rolesQuery = rolesQuery.Where(role => role.Name.ToLower().Contains(search));
                }

                var totalCount = await rolesQuery.CountAsync();

                if (!string.IsNullOrWhiteSpace(query.SortBy))
                {
                    bool isDesc = query.SortOrder?.ToLower() == "desc";

                    rolesQuery = query.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? rolesQuery.OrderByDescending(role => role.Name) : rolesQuery.OrderBy(role => role.Name),
                        _ => rolesQuery.OrderBy(role => role.Id)
                    };
                }
                else
                {
                    rolesQuery = rolesQuery.OrderBy(role => role.Name);
                }

                var items = await rolesQuery
                    .Skip((query.PageNr - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .ToListAsync();

                var pagedResult = new PagedResult<IdentityRole>(items, totalCount, query.PageNr, query.PageSize);

                return ServiceResult<PagedResult<IdentityRole>>
                    .Ok(pagedResult, "Roles retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<IdentityRole>>
                    .Failure("An error occurred while retrieving roles.");
            }
        }

        public async Task<ServiceResult<List<SelectRoleDto>>> GetRolesListAsync()
        {
            try
            {
                var roles = await _roleManager.Roles
                    .Select(role => new SelectRoleDto { Id = role.Id, Name = role.Name })
                    .ToListAsync();

                if (roles == null || roles.Count == 0)
                {
                    return ServiceResult<List<SelectRoleDto>>
                        .Failure("No roles found.");
                }

                return ServiceResult<List<SelectRoleDto>>
                    .Ok(roles, "Roles list retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<SelectRoleDto>>
                    .Failure("An error occurred while retrieving the roles list.");
            }
        }
    }
}
