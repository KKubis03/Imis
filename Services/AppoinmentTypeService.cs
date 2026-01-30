using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class AppoinmentTypeService : BaseService<AppointmentType, AppointmentTypeDto, NewAppointmentTypeDto, AppointmentTypeDto>
    {
        public AppoinmentTypeService(MyDbContext dbContext) : base(dbContext)
        {
        }
        public override async Task<AppointmentTypeDto> CreateAsync(NewAppointmentTypeDto newAppointmentType)
        {
            var appointmentType = new AppointmentType
            {
                Name = newAppointmentType.Name,
                Description = newAppointmentType.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            await _context.AppointmentTypes.AddAsync(appointmentType);
            await _context.SaveChangesAsync();
            return ToDto(appointmentType);
        }
        public override async Task<IEnumerable<AppointmentTypeDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.AppointmentTypes
                .Where(p => p.IsActive);
            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();
                query = query.Where(d =>
                    d.Name.ToLower().Contains(searchInput));
            }
            var appointmentTypes = await query.ToListAsync();
            return appointmentTypes.Select(ToDto);
        }
        public override async Task<AppointmentTypeDto?> GetByIdAsync(int id)
        {
            var appointmentType = await _context.AppointmentTypes
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
            return appointmentType == null ? null : ToDto(appointmentType);
        }
        public override async Task<AppointmentTypeDto> UpdateAsync(AppointmentTypeDto appointmentTypeDto)
        {
            var appointmentType = await _context.AppointmentTypes.FindAsync(appointmentTypeDto.Id);
            if (appointmentType == null || !appointmentType.IsActive)
            {
                throw new KeyNotFoundException("Appointment Type not found");
            }
            appointmentType.Name = appointmentTypeDto.Name;
            appointmentType.Description = appointmentTypeDto.Description;
            _context.AppointmentTypes.Update(appointmentType);
            await _context.SaveChangesAsync();
            return ToDto(appointmentType);
        }
        public override async Task<bool> DeleteAsync(int id)
        {
            var appointmentType = await _context.AppointmentTypes.FindAsync(id);
            if (appointmentType == null || !appointmentType.IsActive)
            {
                return false;
            }
            appointmentType.IsActive = false;
            appointmentType.DeleteDateTime = DateTime.UtcNow;
            _context.AppointmentTypes.Update(appointmentType);
            await _context.SaveChangesAsync();
            return true;
        }
        public AppointmentTypeDto ToDto(AppointmentType appointmentType)
        {
            return new AppointmentTypeDto
            {
                Id = appointmentType.Id,
                Name = appointmentType.Name,
                Description = appointmentType.Description
            };
        }
    }
}
