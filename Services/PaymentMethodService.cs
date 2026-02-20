using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class PaymentMethodService :
        BaseService<PaymentMethod,PaymentMethodDto, PaymentMethodDto, NewPaymentMethodDto, PaymentMethodDto, PagedQueryParameters, LookupDto>
    {
        public PaymentMethodService(MyDbContext context) : base(context)
        {
        }

        public override async Task<ServiceResult<PaymentMethodDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.PaymentsMethods
                    .Where(method => method.Id == id && method.IsActive)
                    .Select(method => new PaymentMethodDto
                    {
                        Id = method.Id,
                        MethodName = method.MethodName,
                        Description = method.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<PaymentMethodDto>
                        .Failure("Payment method not found.");
                }

                return ServiceResult<PaymentMethodDto>
                    .Ok(dto, "Payment method retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PaymentMethodDto>
                    .Failure("An error occurred while retrieving the payment method.");
            }
        }

        public override async Task<ServiceResult<PagedResult<PaymentMethodDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.PaymentsMethods
                    .Where(method => method.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(method =>
                        method.MethodName.Contains(search) ||
                        method.Description.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(method => method.MethodName) :
                            query.OrderBy(method => method.MethodName),
                        "description" => isDesc ? query.OrderByDescending(method => method.Description) :
                            query.OrderBy(method => method.Description),
                        _ => query.OrderBy(method => method.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(method => method.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(method => new PaymentMethodDto
                    {
                        Id = method.Id,
                        MethodName = method.MethodName,
                        Description = method.Description
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<PaymentMethodDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<PaymentMethodDto>>
                    .Ok(pagedResult, "Payment methods retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<PaymentMethodDto>>
                    .Failure("An error occurred while retrieving payment methods.");
            }
        }

        public override async Task<ServiceResult<PaymentMethodDto>> CreateAsync(NewPaymentMethodDto newPaymentMethodDto)
        {
            try
            {
                var paymentMethod = await _context.PaymentsMethods
                    .FirstOrDefaultAsync(method => method.MethodName == newPaymentMethodDto.MethodName && method.IsActive);

                if (paymentMethod != null)
                {
                    return ServiceResult<PaymentMethodDto>
                        .Failure("A payment method with the same name already exists.");
                }

                paymentMethod = new PaymentMethod
                {
                    MethodName = newPaymentMethodDto.MethodName,
                    Description = newPaymentMethodDto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.PaymentsMethods.Add(paymentMethod);
                await _context.SaveChangesAsync();

                var dto = new PaymentMethodDto
                {
                    Id = paymentMethod.Id,
                    MethodName = paymentMethod.MethodName,
                    Description = paymentMethod.Description
                };

                return ServiceResult<PaymentMethodDto>
                    .Ok(dto, "Payment method created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PaymentMethodDto>
                    .Failure("An error occurred while creating the payment method.");
            }
        }

        public override async Task<ServiceResult<PaymentMethodDto>> UpdateAsync(PaymentMethodDto editPaymentMethodDto)
        {
            try
            {
                var existingMethod = await _context.PaymentsMethods
                    .FirstOrDefaultAsync(method => method.MethodName == editPaymentMethodDto.MethodName
                        && method.Id != editPaymentMethodDto.Id && method.IsActive);
                if (existingMethod != null)
                {
                    return ServiceResult<PaymentMethodDto>
                        .Failure("A payment method with the same name already exists.");
                }

                var paymentMethod = await _context.PaymentsMethods.FindAsync(editPaymentMethodDto.Id);

                if (paymentMethod == null)
                {
                    return ServiceResult<PaymentMethodDto>
                        .Failure("Payment method not found.");
                }

                paymentMethod.MethodName = editPaymentMethodDto.MethodName;
                paymentMethod.Description = editPaymentMethodDto.Description;
                paymentMethod.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new PaymentMethodDto
                {
                    Id = paymentMethod.Id,
                    MethodName = paymentMethod.MethodName,
                    Description = paymentMethod.Description
                };

                return ServiceResult<PaymentMethodDto>
                    .Ok(resultDto, "Payment method updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PaymentMethodDto>
                    .Failure("An error occurred while updating the payment method.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var paymentMethod = await _context.PaymentsMethods
                    .FirstOrDefaultAsync(method => method.Id == id && method.IsActive);

                if (paymentMethod == null)
                {
                    return ServiceResult
                        .Failure("Payment method not found.");
                }

                paymentMethod.IsActive = false;
                paymentMethod.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Payment method deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the payment method.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.PaymentsMethods
                    .Where(method => method.IsActive)
                    .Select(method => new LookupDto
                    {
                        Id = method.Id,
                        DisplayName = method.MethodName
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Payment methods lookup retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while retrieving payment methods lookup.");
            }
        }
    }
}
