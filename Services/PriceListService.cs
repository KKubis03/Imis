namespace Imis.Services
{
    using System.Numerics;
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Conventions;

    public class PriceListService : BaseService<PriceList,PriceListDto,  NewPriceListDto, EditPriceListDto>
    {
        public PriceListService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PriceListDto> CreateAsync(NewPriceListDto newPriceListDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var oldPrice = await _context.PriceLists
                    .FirstOrDefaultAsync(p => p.AppointmentTypeId == newPriceListDto.AppointmentTypeId && p.IsActive);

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

                await transaction.CommitAsync();

                return await GetByIdAsync(newPriceList.Id);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public override async Task<PriceListDto> UpdateAsync(EditPriceListDto editPriceListDto)
        {
            var priceList = await _context.PriceLists.FindAsync(editPriceListDto.Id);
            if (priceList == null || !priceList.IsActive)
            {
                throw new KeyNotFoundException("Price List not found");
            }
            priceList.Price = editPriceListDto.Price;
            priceList.EditDateTime = DateTime.UtcNow;
            _context.PriceLists.Update(priceList);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(priceList.Id);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var priceList = await _context.PriceLists.FindAsync(id);
            if (priceList == null || !priceList.IsActive)
            {
                return false;
            }
            priceList.IsActive = false;
            priceList.DeleteDateTime = DateTime.UtcNow;
            _context.PriceLists.Update(priceList);
            await _context.SaveChangesAsync();
            return true;
        }

        public override async Task<PriceListDto?> GetByIdAsync(int id)
        {
            var priceList = await _context.PriceLists
                .Include(p => p.AppointmentType)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            return priceList == null ? null : ToDto(priceList);
        }

        public override async Task<IEnumerable<PriceListDto>> GetAllAsync(string searchInput)
        {
            var query = _context.PriceLists
                .Include(p => p.AppointmentType)
                .Where(p => p.IsActive);
            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();
                query = query.Where(d =>
                    d.AppointmentType.Name.ToLower().Contains(searchInput));
            }
            var priceLists = await query.ToListAsync();
            return priceLists.Select(ToDto);
        }
        public async Task<decimal> GetPriceByAppointmentTypeId(int AppointmentTypeId)
        {
            var priceList = await _context.PriceLists
                .FirstOrDefaultAsync(p => p.AppointmentTypeId == AppointmentTypeId && p.IsActive);
            if (priceList == null)
            {
                throw new KeyNotFoundException("Price not found for the given Appointment Type");
            }
            return priceList.Price;
        }

        public PriceListDto ToDto(PriceList priceList)
        {
            return new PriceListDto
            {
                Id = priceList.Id,
                AppointmentTypeId = priceList.AppointmentTypeId,
                AppointmentTypeName = priceList.AppointmentType.Name,
                Price = priceList.Price
            };
        }
    }
}
