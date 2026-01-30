namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Microsoft.EntityFrameworkCore;

    public class DiscountService : BaseService<Discount, DiscountDto, NewDiscountDto, DiscountDto>
    {
        public DiscountService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<DiscountDto?> GetByIdAsync(int id)
        {
            var discount = await _context.Discounts
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
            return discount == null ? null : ToDto(discount);
        }

        public override async Task<IEnumerable<DiscountDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.Discounts
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(d =>
                    d.Name.ToLower().Contains(searchInput));
            }

            var discounts = await query.ToListAsync();
            return discounts.Select(ToDto);
        }

        public override async Task<DiscountDto> CreateAsync(NewDiscountDto dto)
        {
            var discount = new Discount
            {
                Name = dto.Name,
                Percentage = dto.Percentage,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.Discounts.Add(discount);
            await _context.SaveChangesAsync();
            return ToDto(discount);
        }

        public override async Task<DiscountDto> UpdateAsync(DiscountDto dto)
        {
            return dto;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var discount = await _context.Discounts.FindAsync(id);
            if (discount == null || !discount.IsActive)
            {
                return false;
            }
            discount.IsActive = false;
            discount.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private static DiscountDto ToDto(Discount discount) =>
            new()
            {
                Id = discount.Id,
                Name = discount.Name,
                Percentage = discount.Percentage
            };
    }
}
