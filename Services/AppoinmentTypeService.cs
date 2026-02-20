namespace Imis.Services
{
    using System.Collections.Generic;
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class AppoinmentTypeService :
        BaseService<AppointmentType, AppointmentTypeDto, AppointmentTypeDto, NewAppointmentTypeDto, AppointmentTypeDto, PagedQueryParameters, LookupDto>
    {
        protected PriceListService _priceListService;

        public AppoinmentTypeService(MyDbContext dbContext, PriceListService priceListService) : base(dbContext)
        {
            _priceListService = priceListService;
        }

        public override async Task<ServiceResult<AppointmentTypeDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.AppointmentTypes
                    .Where(type => type.Id == id && type.IsActive)
                    .Select(type => new AppointmentTypeDto
                    {
                        Id = type.Id,
                        Name = type.Name,
                        Description = type.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<AppointmentTypeDto>
                        .Failure("Appointment type not found.");
                }

                return ServiceResult<AppointmentTypeDto>
                    .Ok(dto, "Appointment type retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentTypeDto>
                    .Failure("An error occurred while retrieving the appointment type.");
            }
        }


        public override async Task<ServiceResult<PagedResult<AppointmentTypeDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.AppointmentTypes
                    .Where(type => type.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim().ToLower();
                    query = query.Where(type => type.Name.ToLower().Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(type => type.Name) : query.OrderBy(type => type.Name),
                        "description" => isDesc ? query.OrderByDescending(type => type.Description) : query.OrderBy(type => type.Description),
                        _ => query.OrderBy(type => type.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(type => type.Id);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(type => new AppointmentTypeDto
                    {
                        Id = type.Id,
                        Name = type.Name,
                        Description = type.Description,
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<AppointmentTypeDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<AppointmentTypeDto>>
                    .Ok(pagedResult, "Appointment types retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<AppointmentTypeDto>>
                    .Failure("An error occurred while retrieving appointment types.");
            }
        }

        public override async Task<ServiceResult<AppointmentTypeDto>> CreateAsync(NewAppointmentTypeDto newAppointmentType)
        {
            try
            {
                var nameExists = await _context.AppointmentTypes
                    .AnyAsync(at => at.Name.ToLower() == newAppointmentType.Name.ToLower() && at.IsActive);

                if (nameExists)
                {
                    return ServiceResult<AppointmentTypeDto>
                        .Failure($"An appointment type with the name '{newAppointmentType.Name}' already exists in the system.");
                }

                var appointmentType = new AppointmentType
                {
                    Name = newAppointmentType.Name,
                    Description = newAppointmentType.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.AppointmentTypes.Add(appointmentType);
                await _context.SaveChangesAsync();

                var resultDto = new AppointmentTypeDto
                {
                    Id = appointmentType.Id,
                    Name = appointmentType.Name,
                    Description = appointmentType.Description
                };

                return ServiceResult<AppointmentTypeDto>
                    .Ok(resultDto, $"Appointment type '{appointmentType.Name}' was created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentTypeDto>
                    .Failure($"Failed to save the appointment type '{newAppointmentType.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult<AppointmentTypeDto>> UpdateAsync(AppointmentTypeDto dto)
        {
            try
            {
                var appointmentType = await _context.AppointmentTypes
                    .FirstOrDefaultAsync(appointmentType => appointmentType.Id == dto.Id && appointmentType.IsActive);

                if (appointmentType == null)
                {
                    return ServiceResult<AppointmentTypeDto>
                        .Failure($"Update failed: Appointment type with ID {dto.Id} was not found.");
                }

                var nameConflict = await _context.AppointmentTypes
                    .AnyAsync(appointmentType => appointmentType.Name.ToLower() == dto.Name.ToLower()
                                 && appointmentType.Id != dto.Id
                                 && appointmentType.IsActive);

                if (nameConflict)
                {
                    return ServiceResult<AppointmentTypeDto>
                        .Failure($"The name '{dto.Name}' is already assigned to another appointment type.");
                }

                appointmentType.Name = dto.Name;
                appointmentType.Description = dto.Description;
                appointmentType.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new AppointmentTypeDto
                {
                    Id = appointmentType.Id,
                    Name = appointmentType.Name,
                    Description = appointmentType.Description
                };

                return ServiceResult<AppointmentTypeDto>
                    .Ok(resultDto, $"Appointment type '{appointmentType.Name}' has been updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentTypeDto>
                    .Failure($"Failed to update the appointment type '{dto.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var appointmentType = await _context.AppointmentTypes
                    .FirstOrDefaultAsync(appointmentType => appointmentType.Id == id && appointmentType.IsActive);

                if (appointmentType == null)
                {
                    return ServiceResult
                        .Failure("Delete failed: Appointment type was not found.");
                }

                appointmentType.IsActive = false;
                appointmentType.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var pricelistId = _context.PriceLists.Where(pricelist => pricelist.AppointmentTypeId == id).Select(pricelist => pricelist.Id).FirstOrDefault();

                var priceListResult = await _priceListService.DeleteAsync(pricelistId);

                if (!priceListResult.Success)
                {
                    return ServiceResult
                        .Failure("Appointment type was deleted, but an error occurred while deleting the associated price list.");
                }

                return ServiceResult
                    .Ok("Appointment type has been deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the appointment type.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.AppointmentTypes
                    .Where(type => type.IsActive)
                    .Select(type => new LookupDto
                    {
                        Id = type.Id,
                        DisplayName = type.Name
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Lookup data for appointment types retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while fetching appointment types lookup data.");
            }
        }
    }
}
