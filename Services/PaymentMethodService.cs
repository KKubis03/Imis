using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class PaymentMethodService : BaseService<PaymentMethod,PaymentMethodDto, NewPaymentMethodDto, PaymentMethodDto>
    {
        public PaymentMethodService(MyDbContext context) : base(context)
        {
        }
        public override async Task<PaymentMethodDto?> GetByIdAsync(int id)
        {
            var setting = await _context.PaymentsMethods
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return setting == null ? null : ToDto(setting);
        }
        public override async Task<IEnumerable<PaymentMethodDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.PaymentsMethods
                .Where(s => s.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(s =>
                    s.MethodName.ToLower().Contains(searchInput));
            }

            var paymentMethods = await query.ToListAsync();
            return paymentMethods.Select(ToDto);
        }
        public override async Task<PaymentMethodDto> CreateAsync(NewPaymentMethodDto dto)
        {
            var paymentMethod = new PaymentMethod
            {
                MethodName = dto.MethodName,
                Description = dto.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.PaymentsMethods.Add(paymentMethod);
            await _context.SaveChangesAsync();
            return ToDto(paymentMethod);
        }
        public override async Task<PaymentMethodDto> UpdateAsync(PaymentMethodDto dto)
        {
            var paymentMethod = await _context.PaymentsMethods.FindAsync(dto.Id);
            if (paymentMethod == null || !paymentMethod.IsActive)
            {
                throw new KeyNotFoundException($"Payment method with id {dto.Id} not found.");
            }
            paymentMethod.MethodName = dto.MethodName;
            paymentMethod.Description = dto.Description;
            paymentMethod.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(paymentMethod);
        }
        public override async Task<bool> DeleteAsync(int id)
        {
            var paymentMethod = await _context.PaymentsMethods.FindAsync(id);
            if (paymentMethod == null || !paymentMethod.IsActive)
            {
                return false;
            }
            paymentMethod.IsActive = false;
            paymentMethod.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        private PaymentMethodDto ToDto(PaymentMethod paymentMethod)
        {
            return new PaymentMethodDto
            {
                Id = paymentMethod.Id,
                MethodName = paymentMethod.MethodName,
                Description = paymentMethod.Description,
            };
        }
    }
}
