namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class PriceListService :
        BaseService<PriceList, PriceListDto, PriceListDto, NewPriceListDto, EditPriceListDto, PagedQueryParameters, LookupDto>
    {
        public PriceListService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<PriceListDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.PriceLists
                    .Include(price => price.AppointmentType)
                    .Where(price => price.Id == id && price.IsActive)
                    .Select(price => new PriceListDto
                    {
                        Id = price.Id,
                        AppointmentTypeId = price.AppointmentTypeId,
                        AppointmentTypeName = price.AppointmentType.Name,
                        Price = price.Price
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<PriceListDto>
                        .Failure("Price list entry not found.");
                }

                return ServiceResult<PriceListDto>
                    .Ok(dto, "Price list entry retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PriceListDto>
                    .Failure("An error occurred while retrieving the price list entry.");
            }
        }

        public override async Task<ServiceResult<PagedResult<PriceListDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.PriceLists
                    .Include(price => price.AppointmentType)
                    .Where(price => price.IsActive && price.AppointmentType.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(price =>
                        price.AppointmentType.Name.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "appointmenttypename" => isDesc ? query.OrderByDescending(price => price.AppointmentType.Name) :
                            query.OrderBy(price => price.AppointmentType.Name),
                        "price" => isDesc ? query.OrderByDescending(price => price.Price) :
                            query.OrderBy(price => price.Price),
                        _ => query.OrderBy(price => price.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(price => price.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(price => new PriceListDto
                    {
                        Id = price.Id,
                        AppointmentTypeId = price.AppointmentTypeId,
                        AppointmentTypeName = price.AppointmentType.Name,
                        Price = price.Price
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<PriceListDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<PriceListDto>>
                    .Ok(pagedResult, "Price list entries retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<PriceListDto>>
                    .Failure("An error occurred while retrieving price list entries.");
            }
        }

        public override async Task<ServiceResult<PriceListDto>> CreateAsync(NewPriceListDto newPriceListDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var oldPrice = await _context.PriceLists
                    .FirstOrDefaultAsync(price => price.AppointmentTypeId == newPriceListDto.AppointmentTypeId && price.IsActive);

                if (oldPrice != null)
                {
                    oldPrice.IsActive = false;
                    oldPrice.DeleteDateTime = DateTime.UtcNow;
                }

                var newPriceList = new PriceList
                {
                    AppointmentTypeId = newPriceListDto.AppointmentTypeId,
                    Price = newPriceListDto.Price,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                await _context.PriceLists.AddAsync(newPriceList);
                await _context.SaveChangesAsync();

                await _context.Entry(newPriceList).Reference(p => p.AppointmentType).LoadAsync();

                await transaction.CommitAsync();

                var resultDto = new PriceListDto
                {
                    AppointmentTypeName = newPriceList.AppointmentType.Name,
                    Price = newPriceList.Price
                };

                return ServiceResult<PriceListDto>
                    .Ok(resultDto, "Price list entry created successfully.");
            }
            catch
            {
                await transaction.RollbackAsync();
                return ServiceResult<PriceListDto>
                    .Failure("An error occurred while creating the price list entry.");
            }
        }

        public override async Task<ServiceResult<PriceListDto>> UpdateAsync(EditPriceListDto editPriceListDto)
        {
            try
            {
                var priceList = await _context.PriceLists
                    .FirstOrDefaultAsync(priceList => priceList.Id == editPriceListDto.Id && priceList.IsActive);

                if (priceList == null)
                {
                    return ServiceResult<PriceListDto>
                        .Failure("Price list entry not found.");
                }

                priceList.Price = editPriceListDto.Price;
                priceList.EditDateTime = DateTime.UtcNow;

                _context.PriceLists.Update(priceList);
                await _context.SaveChangesAsync();

                await _context.Entry(priceList).Reference(p => p.AppointmentType).LoadAsync();

                var resultDto = new PriceListDto
                {
                    Id = priceList.Id,
                    AppointmentTypeName = priceList.AppointmentType.Name,
                    Price = priceList.Price
                };

                return ServiceResult<PriceListDto>
                    .Ok(resultDto, "Price list entry updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PriceListDto>
                    .Failure("An error occurred while updating the price list entry.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var priceList = await _context.PriceLists
                    .FirstOrDefaultAsync(priceList => priceList.Id == id && priceList.IsActive);

                if (priceList == null)
                {
                    return ServiceResult
                        .Failure("Price list entry not found.");
                }

                priceList.IsActive = false;
                priceList.DeleteDateTime = DateTime.UtcNow;

                _context.PriceLists.Update(priceList);
                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Price list entry deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the price list entry.");
            }
        }

        public async Task<ServiceResult<decimal>> GetPriceByAppointmentTypeIdAsync(int AppointmentTypeId)
        {
            try
            {
                var priceList = await _context.PriceLists
                    .FirstOrDefaultAsync(price => price.AppointmentTypeId == AppointmentTypeId && price.IsActive);

                if (priceList == null)
                {
                    return ServiceResult<decimal>
                        .Failure("Price for the specified appointment type not found.");
                }

                return ServiceResult<decimal>
                    .Ok(priceList.Price, "Price retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<decimal>
                    .Failure("An error occurred while retrieving the price.");
            }
        }

        public async Task<ServiceResult<List<PriceListItemDto>>> GetAllPricesAsync()
        {
            try
            {
                var resultDto = await _context.PriceLists
                    .Include(price => price.AppointmentType)
                    .Where(price => price.IsActive && price.AppointmentType.IsActive)
                    .Select(price => new PriceListItemDto
                    {
                        AppointmentTypeName = price.AppointmentType.Name,
                        AppointmentTypeDescription = price.AppointmentType.Description,
                        Price = price.Price
                    })
                    .ToListAsync();
                if (resultDto == null || !resultDto.Any())
                {
                    return ServiceResult<List<PriceListItemDto>>
                        .Failure("No active price list entries found.");
                }

                return ServiceResult<List<PriceListItemDto>>
                    .Ok(resultDto, "Price list entries retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<PriceListItemDto>>
                    .Failure("An error occurred while retrieving price list entries.");
            }
        }
    }
}
