namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class AppointmentStatusService :
        BaseService<AppointmentStatus, AppointmentsStatusDto, AppointmentsStatusDto, NewAppointmentsStatusDto, EditAppointmentStatusDto, PagedQueryParameters, LookupDto>
    {
        public AppointmentStatusService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<AppointmentsStatusDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.AppointmentsStatuses
                    .Where(status => status.Id == id && status.IsActive)
                    .Select(status => new AppointmentsStatusDto
                    {
                        Id = status.Id,
                        StatusName = status.StatusName,
                        Description = status.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<AppointmentsStatusDto>
                        .Failure("Appointment status not found.");
                }

                return ServiceResult<AppointmentsStatusDto>.Ok(dto, "Appointment status retrieved successfullly.");
            }
            catch (Exception ex)
            {
                return ServiceResult<AppointmentsStatusDto>
                    .Failure("An error occurred while retrieving the appointment status.");
            }
        }

        public override async Task<ServiceResult<PagedResult<AppointmentsStatusDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.AppointmentsStatuses
                    .Where(status => status.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(status => status.StatusName.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(status => status.StatusName) : query.OrderBy(status => status.StatusName),
                        "description" => isDesc ? query.OrderByDescending(status => status.Description) : query.OrderBy(status => status.Description),
                        _ => query.OrderBy(type => type.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(d => d.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(status => new AppointmentsStatusDto
                    {
                        Id = status.Id,
                        StatusName = status.StatusName,
                        Description = status.Description
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<AppointmentsStatusDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<AppointmentsStatusDto>>
                    .Ok(pagedResult, "Appointment statuses retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<AppointmentsStatusDto>>
                    .Failure("An error occurred while retrieving the appointment statuses.");
            }


        }

        public override async Task<ServiceResult<AppointmentsStatusDto>> CreateAsync(NewAppointmentsStatusDto newAppointmentStatusdto)
        {
            try
            {
                var nameExists = await _context.AppointmentsStatuses
                    .AnyAsync(status => status.StatusName.ToLower() == newAppointmentStatusdto.StatusName.ToLower() && status.IsActive);

                if (nameExists)
                {
                    return ServiceResult<AppointmentsStatusDto>
                        .Failure($"An appointment status with the name '{newAppointmentStatusdto.StatusName}' already exists in the system.");
                }

                var status = new AppointmentStatus
                {
                    StatusName = newAppointmentStatusdto.StatusName,
                    Description = newAppointmentStatusdto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.AppointmentsStatuses.Add(status);
                await _context.SaveChangesAsync();

                var resultDto = new AppointmentsStatusDto
                {
                    Id = status.Id,
                    StatusName = status.StatusName,
                    Description = status.Description
                };

                return ServiceResult<AppointmentsStatusDto>
                    .Ok(resultDto, $"Appointment status '{status.StatusName}' was created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<AppointmentsStatusDto>
                    .Failure($"Failed to save the appointment status '{newAppointmentStatusdto.StatusName}' due to a database error.");
            }
        }

        public override async Task<ServiceResult<AppointmentsStatusDto>> UpdateAsync(EditAppointmentStatusDto editAppointmentStatusDto)
        {
            try
            {
                var status = await _context.AppointmentsStatuses
                    .FirstOrDefaultAsync(status => status.Id == editAppointmentStatusDto.Id && status.IsActive);

                if (status == null)
                {
                    return ServiceResult<AppointmentsStatusDto>
                        .Failure("Appointment status not found.");
                }

                var nameExists = await _context.AppointmentsStatuses
                    .AnyAsync(s => s.Id != editAppointmentStatusDto.Id
                        && s.StatusName.ToLower() == editAppointmentStatusDto.StatusName.ToLower() 
                        && s.IsActive);

                if (nameExists)
                {
                    return ServiceResult<AppointmentsStatusDto>
                        .Failure($"An appointment status with the name '{editAppointmentStatusDto.StatusName}' already exists in the system.");
                }

                status.StatusName = editAppointmentStatusDto.StatusName;
                status.Description = editAppointmentStatusDto.Description;
                status.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new AppointmentsStatusDto
                {
                    Id = status.Id,
                    StatusName = status.StatusName,
                    Description = status.Description
                };

                return ServiceResult<AppointmentsStatusDto>
                    .Ok(resultDto, $"Appointment status '{status.StatusName}' was updated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<AppointmentsStatusDto>
                    .Failure($"Failed to update the appointment status '{editAppointmentStatusDto.StatusName}' due to a database error.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var status = await _context.AppointmentsStatuses
                    .FirstOrDefaultAsync(status => status.Id == id && status.IsActive);

                if (status == null)
                {
                    return ServiceResult
                        .Failure("Appointment status not found.");
                }

                status.IsActive = false;
                status.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Appointment status has been deleted successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult
                    .Failure("Failed to delete the appointment status due to a database error.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.AppointmentsStatuses
                    .Where(status => status.IsActive)
                    .Select(status => new LookupDto
                    {
                        Id = status.Id,
                        DisplayName = status.StatusName
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Appointment status lookup data retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while fetching appointment status lookup data.");
            }
        }
    }
}
