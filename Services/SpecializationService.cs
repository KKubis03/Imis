namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class SpecializationService :
        BaseService<Specialization, SpecializationDto, SpecializationDto, NewSpecializationDto, EditSpecializationDto, PagedQueryParameters, LookupDto>
    {
        public SpecializationService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<SpecializationDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Specializations
                    .Where(specialization => specialization.Id == id && specialization.IsActive)
                    .Select(specialization  => new SpecializationDto
                    {
                        Id = specialization.Id,
                        Name = specialization.Name,
                        Description = specialization.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<SpecializationDto>
                        .Failure("Specialization not found.");
                }

                return ServiceResult<SpecializationDto>
                    .Ok(dto, "Specialization retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SpecializationDto>
                    .Failure("An error occurred while retrieving the specialization.");
            }
        }

        public override async Task<ServiceResult<PagedResult<SpecializationDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.Specializations
                    .Where(specialization => specialization.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();

                    query = query.Where(specialization =>
                        specialization.Name.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(specialization => specialization.Name) :
                            query.OrderBy(specialization => specialization.Name),
                        _ => query.OrderBy(specialization => specialization.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(specialization => specialization.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(specialization => new SpecializationDto
                    {
                        Id = specialization.Id,
                        Name = specialization.Name,
                        Description = specialization.Description,
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<SpecializationDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<SpecializationDto>>
                    .Ok(pagedResult, "Specializations retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<SpecializationDto>>
                    .Failure("An error occurred while retrieving specializations.");
            }
        }

        public override async Task<ServiceResult<SpecializationDto>> CreateAsync(NewSpecializationDto newSpecializationDto)
        {
            try
            {
                var nameExists = await _context.Specializations
                    .AnyAsync(specialization => specialization.Name.ToLower() == newSpecializationDto.Name.ToLower() && specialization.IsActive);

                if (nameExists)
                {
                    return ServiceResult<SpecializationDto>
                        .Failure($"A specialization with the name '{newSpecializationDto.Name}' already exists in the system.");
                }

                var specialization = new Specialization
                {
                    Name = newSpecializationDto.Name,
                    Description = newSpecializationDto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Specializations.Add(specialization);
                await _context.SaveChangesAsync();

                var resultDto = new SpecializationDto
                {
                    Id = specialization.Id,
                    Name = specialization.Name,
                    Description = specialization.Description
                };

                return ServiceResult<SpecializationDto>
                    .Ok(resultDto, $"Specialization '{specialization.Name}' was created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SpecializationDto>
                    .Failure($"Failed to save the specialization '{newSpecializationDto.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult<SpecializationDto>> UpdateAsync(EditSpecializationDto editSpecializationDto)
        {
            try
            {
                var nameExists = await _context.Specializations
                    .AnyAsync(specialization => specialization.Name.ToLower() == editSpecializationDto.Name.ToLower()
                    && specialization.Id != editSpecializationDto.Id
                    && specialization.IsActive);

                if (nameExists)
                {
                    return ServiceResult<SpecializationDto>
                        .Failure($"A specialization with the name '{editSpecializationDto.Name}' already exists in the system.");
                }

                var specialization = await _context.Specializations
                    .FirstOrDefaultAsync(specialization => specialization.Id == editSpecializationDto.Id && specialization.IsActive);

                if (specialization == null)
                {
                    return ServiceResult<SpecializationDto>
                        .Failure("Specialization not found.");
                }

                specialization.Name = editSpecializationDto.Name;
                specialization.Description = editSpecializationDto.Description;
                specialization.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDtop = new SpecializationDto
                {
                    Id = specialization.Id,
                    Name = specialization.Name,
                    Description = specialization.Description,
                };

                return ServiceResult<SpecializationDto>
                    .Ok(resultDtop, $"Specialization '{specialization.Name}' was updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SpecializationDto>
                    .Failure($"Failed to update the specialization '{editSpecializationDto.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var specialization = await _context.Specializations
                        .FirstOrDefaultAsync(specialization => specialization.Id == id && specialization.IsActive);

                if (specialization == null)
                {
                    return ServiceResult
                        .Failure("Specialization not found.");
                }

                specialization.IsActive = false;
                specialization.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Specialization deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the specialization.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.Specializations
                 .Where(s => s.IsActive)
                 .Select(s => new LookupDto
                 {
                     Id = s.Id,
                     DisplayName = s.Name
                 })
                 .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Specializations lookup retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while fetching specializations lookup data.");
            }
        }
    }
}
