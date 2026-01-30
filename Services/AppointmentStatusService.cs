namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.SelectDtos;
    using Microsoft.EntityFrameworkCore;

    public class AppointmentStatusService : BaseService<AppointmentsStatus, AppointmentsStatusDto, NewAppointmentsStatusDto, EditAppointmentStatusDto>
    {
        public AppointmentStatusService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<AppointmentsStatusDto?> GetByIdAsync(int id)
        {
            var status = await _context.AppointmentsStatuses
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
           return status == null ? null : ToDto(status);
        }

        public override async Task<IEnumerable<AppointmentsStatusDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.AppointmentsStatuses
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(d =>
                    d.StatusName.ToLower().Contains(searchInput));
            }

            var statuses = await query.ToListAsync();
            return statuses.Select(ToDto);
        }

        public override async Task<AppointmentsStatusDto> CreateAsync(NewAppointmentsStatusDto dto)
        {
            var status = new AppointmentsStatus
            {
                StatusName = dto.StatusName,
                Description = dto.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.AppointmentsStatuses.Add(status);
            await _context.SaveChangesAsync();
            return ToDto(status);
        }

        public override async Task<AppointmentsStatusDto> UpdateAsync(EditAppointmentStatusDto dto)
        {
            var status = await _context.AppointmentsStatuses.FindAsync(dto.Id);
            if (status == null || !status.IsActive)
            {
                throw new KeyNotFoundException($"Appointment status with id {dto.Id} not found.");
            }
            status.StatusName = dto.StatusName;
            status.Description = dto.Description;
            status.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(status);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var status = await _context.AppointmentsStatuses.FindAsync(id);
            if (status == null || !status.IsActive)
            {
                return false;
            }
            status.IsActive = false;
            status.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<SelectDto>> GetStatusesList()
        {
            var statuses = await _context.AppointmentsStatuses
             .Where(d => d.IsActive)
             .Select(d => new SelectDto
             {
                 Id = d.Id,
                 Name = d.StatusName
             })
             .ToListAsync();
            return statuses;
        }
        private static AppointmentsStatusDto ToDto(AppointmentsStatus status) =>
            new()
            {
                Id = status.Id,
                StatusName = status.StatusName,
                Description = status.Description
            };
    }
}
