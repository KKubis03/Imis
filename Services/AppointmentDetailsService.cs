using Imis.Data.Models;
using Imis.Data.Models.Constants;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class AppointmentDetailsService :
        BaseService<AppointmentDetails, AppointmentDetailsDto, AppointmentDetailsDto, NewAppointmentDetailsDto, EditAppointmentDetailsDto, PagedQueryParameters, LookupDto>
    {
        protected readonly AppointmentService _appointmentService;

        public AppointmentDetailsService(MyDbContext dbContext, AppointmentService appointmentService) : base(dbContext)
        {
            _appointmentService = appointmentService;
        }

        public override async Task<ServiceResult<AppointmentDetailsDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.AppointmentsDetails
                    .Where(detail => detail.Id == id && detail.IsActive)
                    .Select(detail => new AppointmentDetailsDto
                    {
                        Id = detail.Id,
                        AppointmentId = detail.AppointmentId,
                        Diagnosis = detail.Diagnosis,
                        Recommendations = detail.Recommendations,
                        Notes = detail.Notes
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<AppointmentDetailsDto>
                        .Failure("Appointment details not found.");
                }

                return ServiceResult<AppointmentDetailsDto>.Ok(dto, "Appointment details retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentDetailsDto>
                    .Failure("An error occurred while retrieving the appointment details.");
            }
        }

        public override async Task<ServiceResult<AppointmentDetailsDto>> CreateAsync(NewAppointmentDetailsDto newDetail)
        {
            var detailsExists = await _context.AppointmentsDetails
                .AnyAsync(ad => ad.AppointmentId == newDetail.AppointmentId && ad.IsActive);

            if (detailsExists)
            {
                return ServiceResult<AppointmentDetailsDto>
                    .Failure($"Appointment details already exist for Appointment ID {newDetail.AppointmentId}.");
            }

            try
            {
                var detail = new AppointmentDetails
                {
                    AppointmentId = newDetail.AppointmentId,
                    Diagnosis = newDetail.Diagnosis,
                    Recommendations = newDetail.Recommendations,
                    Notes = newDetail.Notes,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.AppointmentsDetails.Add(detail);
                await _context.SaveChangesAsync();

                var dto = new AppointmentDetailsDto
                {
                    Id = detail.Id,
                    AppointmentId = detail.AppointmentId,
                    Diagnosis = detail.Diagnosis,
                    Recommendations = detail.Recommendations,
                    Notes = detail.Notes
                };

                await _appointmentService.UpdateAppointmentStatus(dto.AppointmentId, DefaultSettingsKeys.AppointmentInprogressStatusName);

                return ServiceResult<AppointmentDetailsDto>
                    .Ok(dto, "Appointment details created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentDetailsDto>
                    .Failure("An error occurred while creating the appointment details.");
            }
        }

        public override async Task<ServiceResult<AppointmentDetailsDto>> UpdateAsync(EditAppointmentDetailsDto dto)
        {
            var details = await _context.AppointmentsDetails
                .FirstOrDefaultAsync(details => details.Id == dto.Id && details.IsActive);

            if (details == null)
            {
                return ServiceResult<AppointmentDetailsDto>
                    .Failure("Update failed: Appointment details was not found.");
            }

            try
            {
                details.Diagnosis = dto.Diagnosis;
                details.Recommendations = dto.Recommendations;
                details.Notes = dto.Notes;
                details.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new AppointmentDetailsDto
                {
                    Id = details.Id,
                    AppointmentId = details.AppointmentId,
                    Diagnosis = details.Diagnosis,
                    Recommendations = details.Recommendations,
                    Notes = details.Notes
                };

                return ServiceResult<AppointmentDetailsDto>
                    .Ok(resultDto, "Appointment details updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentDetailsDto>
                    .Failure("An error occurred while updating the appointment details.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var details = await _context.AppointmentsDetails
                    .FirstOrDefaultAsync(details => details.Id == id && details.IsActive);

                if (details == null)
                {
                    return ServiceResult
                        .Failure($"Delete failed: Appointment details with ID {id} was not found.");
                }

                details.IsActive = false;
                details.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Appointment details deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the appointment details.");
            }
        }

        //public async Task<AppointmentDetailsDto?> GetByAppointmentIdAsync(int appointmentId)
        //{
        //    var detail = await _context.AppointmentsDetails
        //        .FirstOrDefaultAsync(ad => ad.AppointmentId == appointmentId && ad.IsActive);
        //    return detail == null ? null : new AppointmentDetailsDto
        //    {
        //        Id = detail.Id,
        //        AppointmentId = detail.AppointmentId,
        //        Diagnosis = detail.Diagnosis,
        //        Recommendations = detail.Recommendations,
        //        Notes = detail.Notes
        //    };
        //}
    }
}
