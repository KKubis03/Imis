using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class InvoiceStatusService : BaseService<InvoiceStatus, InvoiceStatusDto, NewInvoiceStatusDto, InvoiceStatusDto>
    {
        public InvoiceStatusService(MyDbContext context) : base(context)
        {
        }
        public override async Task<InvoiceStatusDto?> GetByIdAsync(int id)
        {
            var status = await _context.InvoiceStatuses
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return status == null ? null : ToDto(status);
        }
        public override async Task<IEnumerable<InvoiceStatusDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.InvoiceStatuses
                .Where(s => s.IsActive);
            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();
                query = query.Where(s =>
                    s.StatusName.ToLower().Contains(searchInput));
            }
            var statuses = await query.ToListAsync();
            return statuses.Select(ToDto);
        }
        public override async Task<InvoiceStatusDto> CreateAsync(NewInvoiceStatusDto dto)
        {
            var status = new InvoiceStatus
            {
                StatusName = dto.StatusName,
                Description = dto.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.InvoiceStatuses.Add(status);
            await _context.SaveChangesAsync();
            return ToDto(status);
        }
        public override async Task<InvoiceStatusDto> UpdateAsync(InvoiceStatusDto dto)
        {
            var status = await _context.InvoiceStatuses.FindAsync(dto.Id);
            if (status == null || !status.IsActive)
            {
                throw new KeyNotFoundException($"Invoice status with id {dto.Id} not found.");
            }
            status.StatusName = dto.StatusName;
            status.Description = dto.Description;
            status.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(status);
        }
        public override async Task<bool> DeleteAsync(int id)
        {
            var status = await _context.InvoiceStatuses.FindAsync(id);
            if (status == null || !status.IsActive)
            {
                return false;
            }
            status.IsActive = false;
            status.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        private InvoiceStatusDto ToDto(InvoiceStatus entity)
        {
            return new InvoiceStatusDto
            {
                Id = entity.Id,
                StatusName = entity.StatusName,
                Description = entity.Description
            };
        }
    }
}
