namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class DepartmentService :
        BaseService<Department, DepartmentDto, DepartmentDto, NewDepartmentDto, EditDepartmentDto, PagedQueryParameters, LookupDto>
    {
        public DepartmentService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<DepartmentDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Departments
                    .Where(department => department.Id == id && department.IsActive)
                    .Select(department => new DepartmentDto
                    {
                        Id = department.Id,
                        Name = department.Name,
                        Description = department.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<DepartmentDto>
                        .Failure("Department not found.");
                }

                return ServiceResult<DepartmentDto>
                    .Ok(dto, "Department retrieved successfullly.");
            }
            catch (Exception ex)
            {
                return ServiceResult<DepartmentDto>
                    .Failure("An error occurred while retrieving the department.");
            }
        }

        public override async Task<ServiceResult<PagedResult<DepartmentDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.Departments
                    .Where(department => department.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(department => department.Name.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(department => department.Name) : query.OrderBy(department => department.Name),
                        "description" => isDesc ? query.OrderByDescending(department => department.Description) : query.OrderBy(department => department.Description),
                        _ => query.OrderBy(department => department.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(department => department.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(department => new DepartmentDto
                    {
                        Id = department.Id,
                        Name = department.Name,
                        Description = department.Description
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<DepartmentDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<DepartmentDto>>
                    .Ok(pagedResult, "Departments retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<DepartmentDto>>
                    .Failure("An error occurred while retrieving the departments.");
            }
        }

        public override async Task<ServiceResult<DepartmentDto>> CreateAsync(NewDepartmentDto newDepartmentDto)
        {
            try
            {
                var nameExists = await _context.Departments
                    .AnyAsync(department => department.Name == newDepartmentDto.Name && department.IsActive);

                if (nameExists)
                {
                    return ServiceResult<DepartmentDto>
                        .Failure($"A department with the name '{newDepartmentDto.Name}' already exists.");
                }

                var department = new Department
                {
                    Name = newDepartmentDto.Name,
                    Description = newDepartmentDto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Departments.Add(department);
                await _context.SaveChangesAsync();

                var resultDto = new DepartmentDto
                {
                    Id = department.Id,
                    Name = department.Name,
                    Description = department.Description
                };

                return ServiceResult<DepartmentDto>
                    .Ok(resultDto, "Department created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<DepartmentDto>
                    .Failure("An error occurred while creating the department.");
            }
        }

        public override async Task<ServiceResult<DepartmentDto>> UpdateAsync(EditDepartmentDto editDepartmentDto)
        {
            try
            {
                var nameExists = await _context.Departments
                    .AnyAsync(department => department.Name == editDepartmentDto.Name
                    && department.Id != editDepartmentDto.Id
                    && department.IsActive);

                if (nameExists)
                {
                    return ServiceResult<DepartmentDto>
                        .Failure($"A department with the name '{editDepartmentDto.Name}' already exists.");
                }

                var department = await _context.Departments
                    .FirstOrDefaultAsync(department => department.Id == editDepartmentDto.Id
                    && department.IsActive);

                if (department == null)
                {
                    return ServiceResult<DepartmentDto>
                        .Failure("Department not found.");
                }

                department.Name = editDepartmentDto.Name;
                department.Description = editDepartmentDto.Description;
                department.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new DepartmentDto
                {
                    Id = department.Id,
                    Name = department.Name,
                    Description = department.Description
                };

                return ServiceResult<DepartmentDto>
                    .Ok(resultDto, "Department updated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<DepartmentDto>
                    .Failure("An error occurred while updating the department.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var department = await _context.Departments
                    .FirstOrDefaultAsync(department => department.Id == id
                    && department.IsActive);

                if (department == null)
                {
                    return ServiceResult
                        .Failure("Department not found.");
                }

                department.IsActive = false;
                department.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Department deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the department.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.Departments
                    .Where(department => department.IsActive)
                    .Select(department => new LookupDto
                    {
                        Id = department.Id,
                        DisplayName = department.Name
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Department lookup data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while fetching department lookup data.");
            }
        }

        public async Task<ServiceResult<List<DepartmentWithDoctorsDto>>> GetAllWithDoctorsAsync()
        {
            try
            {
                var departmentsWithDoctors = await _context.Departments
                    .Include(department => department.Doctors)
                        .ThenInclude(doctor => doctor.Specialization)
                    .Where(department => department.IsActive && department.Doctors.Where(doctor => doctor.IsActive).Count() > 0)
                    .Select(department => new DepartmentWithDoctorsDto
                    {
                        DepartmentName = department.Name,
                        Doctors = department.Doctors
                            .Where(doctor => doctor.IsActive)
                            .Select(doctor => new DoctorListItemDto
                            {
                                FullName = doctor.FirstName + " " + doctor.LastName,
                                Specialization = doctor.Specialization.Name
                            })
                            .ToList()
                    })
                    .ToListAsync();

                return ServiceResult<List<DepartmentWithDoctorsDto>>
                    .Ok(departmentsWithDoctors, "Departments with doctors retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<DepartmentWithDoctorsDto>>
                    .Failure("An error occurred while retrieving departments with doctors.");
            }
        }
    }
}
