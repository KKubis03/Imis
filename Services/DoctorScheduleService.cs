using System.Globalization;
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
    public class DoctorScheduleService :
        BaseService<DoctorSchedule, DoctorScheduleDto, DoctorScheduleDto, NewDoctorScheduleDto, EditDoctorScheduleDto, PagedQueryParameters, LookupDto>
    {
        public DoctorScheduleService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<DoctorScheduleDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.DoctorSchedules
                    .Include(schedule => schedule.Doctor)
                    .Where(schedule => schedule.Id == id && schedule.IsActive)
                    .Select(schedule => new DoctorScheduleDto
                    {
                        Id = schedule.Id,
                        DoctorId = schedule.DoctorId,
                        DoctorName = schedule.Doctor.FirstName,
                        DoctorSurname = schedule.Doctor.LastName,
                        DayOfTheWeek = schedule.DayOfTheWeek,
                        DayOfTheWeekLabel = GetDayOfTheWeekLabelById(schedule.DayOfTheWeek),
                        StartTime = schedule.StartTime,
                        EndTime = schedule.EndTime,
                        SlotDuration = schedule.SlotDuration
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure("Doctor schedule not found.");
                }

                return ServiceResult<DoctorScheduleDto>
                    .Ok(dto, "Doctor schedule retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorScheduleDto>
                    .Failure("An error occurred while retrieving the doctor schedule.");
            }
        }

        public override Task<ServiceResult<PagedResult<DoctorScheduleDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            return Task.FromResult(ServiceResult<PagedResult<DoctorScheduleDto>>.Failure("This service does not implement method (GetAllPaged)."));
        }

        public override async Task<ServiceResult<DoctorScheduleDto>> CreateAsync(NewDoctorScheduleDto newScheduleDto)
        {
            try
            {
                bool alreadyExists = await _context.DoctorSchedules
                    .AnyAsync(s => s.DoctorId == newScheduleDto.DoctorId
                                && s.DayOfTheWeek == (int)newScheduleDto.DayOfTheWeek
                                && s.IsActive);

                if (alreadyExists)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure($"A schedule for Doctor ID {newScheduleDto.DoctorId} on {GetDayOfTheWeekLabelById((int)newScheduleDto.DayOfTheWeek)} already exists.");
                }

                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(doctor => doctor.Id == newScheduleDto.DoctorId && doctor.IsActive);

                if (doctor == null)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure($"Doctor with ID {newScheduleDto.DoctorId} not found.");
                }

                var schedule = new DoctorSchedule
                {
                    Doctor = doctor,
                    DoctorId = newScheduleDto.DoctorId,
                    DayOfTheWeek = (int)newScheduleDto.DayOfTheWeek,
                    StartTime = newScheduleDto.StartTime,
                    EndTime = newScheduleDto.EndTime,
                    SlotDuration = newScheduleDto.SlotDuration,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.DoctorSchedules.Add(schedule);
                await _context.SaveChangesAsync();

                var resultDto = new DoctorScheduleDto
                {
                    Id = schedule.Id,
                    DoctorId = schedule.DoctorId,
                    DoctorName = schedule.Doctor.FirstName,
                    DoctorSurname = schedule.Doctor.LastName,
                    DayOfTheWeek = schedule.DayOfTheWeek,
                    DayOfTheWeekLabel = GetDayOfTheWeekLabelById(schedule.DayOfTheWeek),
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    SlotDuration = schedule.SlotDuration
                };

                return ServiceResult<DoctorScheduleDto>
                    .Ok(resultDto, "Doctor schedule created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorScheduleDto>
                    .Failure("An error occurred while creating the doctor schedule.");
            }
        }

        public override async Task<ServiceResult<DoctorScheduleDto>> UpdateAsync(EditDoctorScheduleDto editScheduleDto)
        {
            try
            {
                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(doctor => doctor.Id == editScheduleDto.DoctorId && doctor.IsActive);

                if (doctor == null)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure($"Doctor with ID {editScheduleDto.DoctorId} not found.");
                }

                var schedule = await _context.DoctorSchedules
                    .FirstOrDefaultAsync(schedule => schedule.Id == editScheduleDto.Id && schedule.IsActive);

                if (schedule == null)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure("Doctor schedule not found.");
                }

                schedule.Doctor = doctor;
                schedule.DoctorId = editScheduleDto.DoctorId;
                schedule.DayOfTheWeek = (int)editScheduleDto.DayOfTheWeek;
                schedule.StartTime = editScheduleDto.StartTime;
                schedule.EndTime = editScheduleDto.EndTime;
                schedule.SlotDuration = editScheduleDto.SlotDuration;
                schedule.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new DoctorScheduleDto
                {
                    Id = schedule.Id,
                    DoctorId = schedule.DoctorId,
                    DoctorName = schedule.Doctor.FirstName,
                    DoctorSurname = schedule.Doctor.LastName,
                    DayOfTheWeek = schedule.DayOfTheWeek,
                    DayOfTheWeekLabel = GetDayOfTheWeekLabelById(schedule.DayOfTheWeek),
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    SlotDuration = schedule.SlotDuration
                };

                return ServiceResult<DoctorScheduleDto>
                    .Ok(resultDto, "Doctor schedule updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorScheduleDto>
                    .Failure("An error occurred while updating the doctor schedule.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var schedule = await _context.DoctorSchedules
                    .FirstOrDefaultAsync(schedule => schedule.Id == id && schedule.IsActive);

                if (schedule == null)
                {
                    return ServiceResult<DoctorScheduleDto>
                        .Failure("Doctor schedule not found.");
                }

                schedule.IsActive = false;
                schedule.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult.Ok("Schedule has been deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the doctor schedule.");
            }
        }

        public async Task<ServiceResult<List<string>>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            try
            {
                var dayOfWeek = (int)date.DayOfWeek;
                var now = DateTime.Now;

                var schedule = await _context.DoctorSchedules
                    .FirstOrDefaultAsync(s => s.DoctorId == doctorId && s.DayOfTheWeek == dayOfWeek);

                if (schedule == null)
                {
                    return ServiceResult<List<string>>
                        .Failure($"Doctor does not work on {GetDayOfTheWeekLabelById(dayOfWeek)}.");
                }

                var occupiedSlots = await _context.Appointments
                    .Where(appointment => appointment.DoctorId == doctorId
                                         && appointment.AppointmentDate.Date == date.Date
                                         && appointment.IsActive
                                         && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName)
                    .Select(appointment => appointment.AppointmentDate.TimeOfDay)
                    .ToListAsync();

                var availableSlots = new List<string>();
                var currentSlot = schedule.StartTime;
                var endTime = schedule.EndTime;
                var duration = schedule.SlotDuration;

                while (currentSlot.Add(duration.ToTimeSpan()) <= endTime)
                {
                    var currentAsTimeSpan = currentSlot.ToTimeSpan();

                    bool isOccupied = occupiedSlots.Any(s => s == currentAsTimeSpan);

                    bool isPast = false;
                    if (date.Date == now.Date)
                    {
                        isPast = currentAsTimeSpan <= now.TimeOfDay;
                    }

                    if (!isOccupied && !isPast)
                    {
                        availableSlots.Add(currentSlot.ToString(@"HH\:mm"));
                    }

                    currentSlot = currentSlot.Add(duration.ToTimeSpan());
                }

                if (availableSlots.Count == 0)
                {
                    return ServiceResult<List<string>>
                        .Failure("No available slots for the selected date.");
                }

                return ServiceResult<List<string>>
                    .Ok(availableSlots, "Available slots retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<string>>
                    .Failure("An error occurred while retrieving available slots.");
            }
        }

        public async Task<ServiceResult<List<DoctorScheduleDto>>> GetSchedulesByDoctorIdAsync(int doctorId)
        {
            try
            {
                var doctorExists = await _context.Doctors
                    .AnyAsync(d => d.Id == doctorId && d.IsActive);

                if (!doctorExists)
                {
                    return ServiceResult<List<DoctorScheduleDto>>
                        .Failure($"Doctor with ID {doctorId} not found.");
                }

                var scheduleEntities = await _context.DoctorSchedules
                    .Where(s => s.DoctorId == doctorId && s.IsActive)
                    .OrderBy(day => day.DayOfTheWeek == 0 ? 7 : day.DayOfTheWeek)
                    .ToListAsync();

                var resultDtos = scheduleEntities.Select(entity => new DoctorScheduleDto
                {
                    Id = entity.Id,
                    DoctorId = entity.DoctorId,
                    DoctorName = entity.Doctor?.FirstName ?? string.Empty,
                    DoctorSurname = entity.Doctor?.LastName ?? string.Empty,
                    DayOfTheWeek = entity.DayOfTheWeek,
                    DayOfTheWeekLabel = GetDayOfTheWeekLabelById(entity.DayOfTheWeek),
                    StartTime = entity.StartTime,
                    EndTime = entity.EndTime,
                    SlotDuration = entity.SlotDuration
                }).ToList();

                return ServiceResult<List<DoctorScheduleDto>>
                    .Ok(resultDtos, "Doctor schedules retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<DoctorScheduleDto>>
                    .Failure("An error occurred while fetching doctor schedules.");
            }
        }

        private static string GetDayOfTheWeekLabelById(int id)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetDayName((DayOfWeek)id);
        }
    }
}
