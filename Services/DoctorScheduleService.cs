using System.Globalization;
using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class DoctorScheduleService : BaseService<DoctorSchedule, DoctorScheduleDto, NewDoctorScheduleDto, EditDoctorScheduleDto>
    {
        public DoctorScheduleService(MyDbContext dbContext) : base(dbContext)
        {
        }
        public override async Task<DoctorScheduleDto?> GetByIdAsync(int id)
        {
            var schedule = await _context.DoctorSchedules
                .Include(ds => ds.Doctor)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return schedule == null ? null : ToDto(schedule);
        }
        public override async Task<IEnumerable<DoctorScheduleDto>> GetAllAsync(string? searchInput)
        {
            var schedules = await _context.DoctorSchedules
                .Include(ds => ds.Doctor)
                .Where(s => s.IsActive)
                .ToListAsync();
            return schedules.Select(ToDto);
        }
        public override async Task<DoctorScheduleDto> CreateAsync(NewDoctorScheduleDto newSchedule)
        {
            bool alreadyExists = await _context.DoctorSchedules
                .AnyAsync(s => s.DoctorId == newSchedule.DoctorId
                            && s.DayOfTheWeek == (int)newSchedule.DayOfTheWeek
                            && s.IsActive);

            if (alreadyExists)
            {
                throw new InvalidOperationException($"Lekarz o ID {newSchedule.DoctorId} ma już zdefiniowany grafik na ten dzień.");
            }
            var doctor = await _context.Doctors.FindAsync(newSchedule.DoctorId);
            if (doctor == null) throw new Exception("Doctor not found");

            var schedule = new DoctorSchedule
            {
                Doctor = doctor,
                DoctorId = newSchedule.DoctorId,
                DayOfTheWeek = (int)newSchedule.DayOfTheWeek,
                StartTime = newSchedule.StartTime,
                EndTime = newSchedule.EndTime,
                SlotDuration = newSchedule.SlotDuration,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            await _context.DoctorSchedules.AddAsync(schedule);
            await _context.SaveChangesAsync();
            return ToDto(schedule);
        }
        public override async Task<DoctorScheduleDto> UpdateAsync(EditDoctorScheduleDto scheduleDto)
        {
            var doctor = await _context.Doctors.FindAsync(scheduleDto.DoctorId);
            if (doctor == null) throw new Exception("Doctor not found");

            var schedule = await _context.DoctorSchedules.FindAsync(scheduleDto.Id);
            if (schedule == null || !schedule.IsActive)
            {
                throw new KeyNotFoundException("Doctor schedule not found.");
            }
            schedule.Doctor = doctor;
            schedule.DoctorId = scheduleDto.DoctorId;
            schedule.DayOfTheWeek = (int)scheduleDto.DayOfTheWeek;
            schedule.StartTime = scheduleDto.StartTime;
            schedule.EndTime = scheduleDto.EndTime;
            schedule.SlotDuration = scheduleDto.SlotDuration;
            schedule.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(schedule);
        }
        public override async Task<bool> DeleteAsync(int id)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(id);
            if (schedule == null || !schedule.IsActive)
            {
                return false;
            }
            schedule.IsActive = false;
            schedule.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<string>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            var dayOfWeek = (int)date.DayOfWeek;

            var schedule = await _context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.DoctorId == doctorId && s.DayOfTheWeek == dayOfWeek);

            if (schedule == null) return new List<string>();

            var occupiedSlots = await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                         && a.AppointmentDate.Date == date.Date
                         && a.IsActive)
                .Select(a => a.AppointmentDate.TimeOfDay)
                .ToListAsync();

            var availableSlots = new List<string>();
            var currentSlot = schedule.StartTime;
            var endTime = schedule.EndTime;
            var duration = schedule.SlotDuration;

            while (currentSlot.Add(duration.ToTimeSpan()) <= endTime)
            {
                var currentAsTimeSpan = currentSlot.ToTimeSpan();

                if (!occupiedSlots.Any(s => s == currentAsTimeSpan))
                {
                    availableSlots.Add(currentSlot.ToString(@"HH\:mm"));
                }

                currentSlot = currentSlot.Add(duration.ToTimeSpan());
            }

            return availableSlots;
        }
        public async Task<IEnumerable<DoctorScheduleDto>> GetSchedulesByDoctorIdAsync(int doctorId)
        {
            var schedules = await _context.DoctorSchedules
                .Include(ds => ds.Doctor)
                .Where(s => s.DoctorId == doctorId && s.IsActive)
                .OrderBy(day => day.DayOfTheWeek == 0 ? 7 : day.DayOfTheWeek)
                .ToListAsync();
            return schedules.Select(ToDto);
        }
        private static DoctorScheduleDto ToDto(DoctorSchedule entity) =>
            new()
            {
                Id = entity.Id,
                DoctorId = entity.DoctorId,
                DoctorName = entity.Doctor.FirstName,
                DoctorSurname = entity.Doctor.LastName,
                DayOfTheWeek = entity.DayOfTheWeek,
                DayOfTheWeekLabel = GetDayOfTheWeekLabelById(entity.DayOfTheWeek),
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                SlotDuration = entity.SlotDuration
            };
        private static string GetDayOfTheWeekLabelById(int id)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetDayName((DayOfWeek)id);
        }
    }
}
