using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class InvoiceStatusService :
        BaseService<InvoiceStatus, InvoiceStatusDto, InvoiceStatusDto, NewInvoiceStatusDto, InvoiceStatusDto, PagedQueryParameters, LookupDto>
    {
        public InvoiceStatusService(MyDbContext context) : base(context)
        {
        }

        public override async Task<ServiceResult<InvoiceStatusDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.InvoiceStatuses
                .Where(status => status.Id == id && status.IsActive)
                .Select(status => new InvoiceStatusDto
                {
                    Id = status.Id,
                    StatusName = status.StatusName,
                    Description = status.Description
                })
                .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<InvoiceStatusDto>
                        .Failure("Invoice status not found.");
                }

                return ServiceResult<InvoiceStatusDto>.Ok(dto, "Invoice status retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceStatusDto>
                    .Failure("An error occurred while retrieving the invoice status.");
            }
        }

        public override async Task<ServiceResult<PagedResult<InvoiceStatusDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.InvoiceStatuses
                    .Where(status => status.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(status =>
                        status.StatusName.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";
                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(status => status.StatusName)
                        : query.OrderBy(status => status.StatusName),
                        "description" => isDesc ? query.OrderByDescending(status => status.Description)
                        : query.OrderBy(status => status.Description),
                        _ => query.OrderBy(status => status.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(status => status.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(status => new InvoiceStatusDto
                    {
                        Id = status.Id,
                        StatusName = status.StatusName,
                        Description = status.Description
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<InvoiceStatusDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<InvoiceStatusDto>>
                    .Ok(pagedResult, "Invoice statuses retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<InvoiceStatusDto>>
                    .Failure("An error occurred while retrieving invoice statuses.");
            }
        }

        public override async Task<ServiceResult<InvoiceStatusDto>> CreateAsync(NewInvoiceStatusDto newInvoiceStatusDto)
        {
            try
            {
                var existingStatus = await _context.InvoiceStatuses
                    .FirstOrDefaultAsync(status => status.StatusName == newInvoiceStatusDto.StatusName
                    && status.IsActive);

                if (existingStatus != null)
                {
                    return ServiceResult<InvoiceStatusDto>
                        .Failure("An active invoice status with the same name already exists.");
                }

                var status = new InvoiceStatus
                {
                    StatusName = newInvoiceStatusDto.StatusName,
                    Description = newInvoiceStatusDto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.InvoiceStatuses.Add(status);
                await _context.SaveChangesAsync();

                var dto = new InvoiceStatusDto
                {
                    Id = status.Id,
                    StatusName = status.StatusName,
                    Description = status.Description
                };

                return ServiceResult<InvoiceStatusDto>.Ok(dto, "Invoice status created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceStatusDto>
                    .Failure("An error occurred while creating the invoice status.");
            }
        }

        public override async Task<ServiceResult<InvoiceStatusDto>> UpdateAsync(InvoiceStatusDto editInvoiceStatusDto)
        {
            try
            {
                var existingStatus = await _context.InvoiceStatuses
                    .FirstOrDefaultAsync(status => status.Id != editInvoiceStatusDto.Id
                    && status.StatusName == editInvoiceStatusDto.StatusName
                    && status.IsActive);

                if (existingStatus != null)
                {
                    return ServiceResult<InvoiceStatusDto>
                        .Failure("An active invoice status with the same name already exists.");
                }

                var status = await _context.InvoiceStatuses
                    .FirstOrDefaultAsync(status => status.Id == editInvoiceStatusDto.Id && status.IsActive);

                if (status == null)
                {
                    return ServiceResult<InvoiceStatusDto>
                        .Failure("Invoice status not found.");
                }

                status.StatusName = editInvoiceStatusDto.StatusName;
                status.Description = editInvoiceStatusDto.Description;
                status.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var dto = new InvoiceStatusDto
                {
                    Id = status.Id,
                    StatusName = status.StatusName,
                    Description = status.Description
                };

                return ServiceResult<InvoiceStatusDto>.Ok(dto, "Invoice status updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<InvoiceStatusDto>
                    .Failure("An error occurred while updating the invoice status.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var status = await _context.InvoiceStatuses
                    .FirstOrDefaultAsync(status => status.Id == id && status.IsActive);

                if (status == null)
                {
                    return ServiceResult
                        .Failure("Invoice status not found.");
                }

                status.IsActive = false;
                status.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Invoice status deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the invoice status.");
            }
        }
        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var items = await _context.InvoiceStatuses
                    .Where(status => status.IsActive)
                    .OrderBy(status => status.StatusName)
                    .Select(status => new LookupDto
                    {
                        Id = status.Id,
                        DisplayName = status.StatusName
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(items, "Invoice statuses lookup retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while retrieving invoice statuses lookup.");
            }
        }
    }
}
