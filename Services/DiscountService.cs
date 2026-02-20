namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class DiscountService : 
        BaseService<Discount, DiscountDto, DiscountDto, NewDiscountDto, DiscountDto, PagedQueryParameters, LookupDto>
    {
        public DiscountService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<DiscountDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Discounts
                    .Where(discount => discount.Id == id && discount.IsActive)
                    .Select(discount => new DiscountDto
                    {
                        Id = discount.Id,
                        Name = discount.Name,
                        Percentage = discount.Percentage
                    })
                    .FirstOrDefaultAsync();
                if (dto == null)
                {
                    return ServiceResult<DiscountDto>
                        .Failure("Discount not found.");
                }
                return ServiceResult<DiscountDto>
                    .Ok(dto, "Discount retrieved successfullly.");
            }
            catch (Exception ex)
            {
                return ServiceResult<DiscountDto>
                    .Failure("An error occurred while retrieving the discount.");
            }
        }

        public override async Task<ServiceResult<PagedResult<DiscountDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.Discounts
                    .Where(discount => discount.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(discount => discount.Name.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(discount => discount.Name) : query.OrderBy(discount => discount.Name),
                        "percentage" => isDesc ? query.OrderByDescending(discount => discount.Percentage) : query.OrderBy(discount => discount.Percentage),
                        _ => query.OrderBy(discount => discount.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(discount => discount.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(discount => new DiscountDto
                    {
                        Id = discount.Id,
                        Name = discount.Name,
                        Percentage = discount.Percentage
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<DiscountDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<DiscountDto>>
                    .Ok(pagedResult, "Discounts retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<DiscountDto>>
                    .Failure("An error occurred while retrieving the discounts.");
            }
        }

        public override async Task<ServiceResult<DiscountDto>> CreateAsync(NewDiscountDto newDiscountDto)
        {
            try
            {
                var discount = new Discount
                {
                    Name = newDiscountDto.Name,
                    Percentage = newDiscountDto.Percentage,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Discounts.Add(discount);
                await _context.SaveChangesAsync();

                var resultDto = new DiscountDto
                {
                    Id = discount.Id,
                    Name = discount.Name,
                    Percentage = discount.Percentage
                };

                return ServiceResult<DiscountDto>
                    .Ok(resultDto, "Discount created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<DiscountDto>
                    .Failure("An error occurred while creating the discount.");
            }
        }

        public override async Task<ServiceResult<DiscountDto>> UpdateAsync(DiscountDto editDiscountDto)
        {
            return ServiceResult<DiscountDto>
                .Failure("Updating discounts is not supported. Please create a new discount instead.");
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var discount = await _context.Discounts
                    .FirstOrDefaultAsync(discount => discount.Id == id && discount.IsActive);

                if (discount == null)
                {
                    return ServiceResult
                        .Failure("Discount not found.");
                }

                discount.IsActive = false;
                discount.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Discount deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the discount.");
            }
        }
    }
}
