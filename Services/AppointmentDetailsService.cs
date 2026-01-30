using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class AppointmentDetailsService : BaseService<AppointmentsDetail, AppointmentDetailsDto, NewAppointmentDetailsDto, EditAppointmentDetailsDto>
    {
        public AppointmentDetailsService(MyDbContext dbContext) : base(dbContext)
        {
        }
        public override async Task<AppointmentDetailsDto?> GetByIdAsync(int id)
        {
            var detail = await _context.AppointmentsDetails
                .FirstOrDefaultAsync(ad => ad.Id == id && ad.IsActive);
            return detail == null ? null : ToDto(detail);
        }
        public override async Task<IEnumerable<AppointmentDetailsDto>> GetAllAsync(string? searchInput)
        {
            var details = await _context.AppointmentsDetails
                .Where(ad => ad.IsActive)
                .ToListAsync();
            return details.Select(ToDto);
        }
        public override async Task<AppointmentDetailsDto> CreateAsync(NewAppointmentDetailsDto newDetail)
        {
            var detail = new AppointmentsDetail
            {
                AppointmentId = newDetail.AppointmentId,
                Diagnosis = newDetail.Diagnosis,
                Recommendations = newDetail.Recommendations,
                Notes = newDetail.Notes,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            await _context.AppointmentsDetails.AddAsync(detail);
            await _context.SaveChangesAsync();
            return ToDto(detail);
        }
        public override async Task<AppointmentDetailsDto> UpdateAsync(EditAppointmentDetailsDto detailDto)
        {
            var detail = await _context.AppointmentsDetails.FindAsync(detailDto.Id);
            if (detail == null || !detail.IsActive)
            {
                throw new KeyNotFoundException("Appointment detail not found");
            }
            detail.AppointmentId = detailDto.AppointmentId;
            detail.Diagnosis = detailDto.Diagnosis;
            detail.Recommendations = detailDto.Recommendations;
            detail.Notes = detailDto.Notes;
            detail.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(detail);
        }
        public override async Task<bool> DeleteAsync(int id)
        {
            var detail = await _context.AppointmentsDetails.FindAsync(id);
            if (detail == null || !detail.IsActive)
            {
                return false;
            }
            detail.IsActive = false;
            detail.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<AppointmentDetailsDto?> GetByAppointmentIdAsync(int appointmentId)
        {
            var detail = await _context.AppointmentsDetails
                .FirstOrDefaultAsync(ad => ad.AppointmentId == appointmentId && ad.IsActive);
            return detail == null ? null : ToDto(detail);
        }
        public static AppointmentDetailsDto ToDto(AppointmentsDetail detail)
        {
            return new AppointmentDetailsDto
            {
                Id = detail.Id,
                AppointmentId = detail.AppointmentId,
                Diagnosis = detail.Diagnosis,
                Recommendations = detail.Recommendations,
                Notes = detail.Notes
            };
        }
    }
}
