namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class AppointmentService : BaseService<Appointment, AppointmentDto, NewAppointmentDto, EditAppointmentDto>
    {
        public AppointmentService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Where(a => a.Id == id && a.IsActive)
                .Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentTypeId = a.AppointmentTypeId,
                    AppointmentStatusId = a.AppointmentStatusId,
                    AppointmentTypeName = a.AppointmentType.Name,
                    PatientName = a.Patient.FirstName,
                    PatientSurname = a.Patient.LastName,
                    DoctorName = a.Doctor.FirstName,
                    DoctorSurname = a.Doctor.LastName,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentStatusName = a.AppointmentStatus.StatusName,
                    HasDetails = a.AppointmentsDetails.Any(ad => ad.IsActive),
                    InvoiceId = _context.Invoices
                        .Where(invoice => invoice.AppointmentId == a.Id && invoice.IsActive)
                        .Select(invoice => (int?)invoice.Id)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
        }

        public override async Task<IEnumerable<AppointmentDto>> GetAllAsync(string? search)
        {
            var appointments = _context.Appointments.Where(a => a.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                appointments = appointments.Where(a => a.Patient.LastName.Contains(search));
            }

            return await appointments
                .Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentTypeId = a.AppointmentTypeId,
                    AppointmentStatusId = a.AppointmentStatusId,
                    AppointmentTypeName = a.AppointmentType.Name,
                    PatientName = a.Patient.FirstName,
                    PatientSurname = a.Patient.LastName,
                    DoctorName = a.Doctor.FirstName,
                    DoctorSurname = a.Doctor.LastName,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentStatusName = a.AppointmentStatus.StatusName,
                    HasDetails = a.AppointmentsDetails.Any(ad => ad.IsActive),
                    InvoiceId = _context.Invoices
                        .Where(invoice => invoice.AppointmentId == a.Id && invoice.IsActive)
                        .Select(invoice => (int?)invoice.Id)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        public override async Task<AppointmentDto> CreateAsync(NewAppointmentDto newAppointment)
        {
            await ValidateAppointmentAsync(newAppointment);
            var appointment = new Appointment
            {
                PatientId = newAppointment.PatientId,
                DoctorId = newAppointment.DoctorId,
                AppointmentDate = newAppointment.AppointmentDate,
                AppointmentTypeId = newAppointment.AppointmentTypeId,
                AppointmentStatusId = 5,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(appointment.Id);
        }

        public override async Task<AppointmentDto> UpdateAsync(EditAppointmentDto appointmentDto)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentDto.Id);
            if (appointment == null || !appointment.IsActive)
            {
                throw new KeyNotFoundException("Appointment not found");
            }

            appointment.PatientId = appointmentDto.PatientId;
            appointment.DoctorId = appointmentDto.DoctorId;
            appointment.AppointmentTypeId = appointmentDto.AppointmentTypeId;
            appointment.AppointmentDate = appointmentDto.AppointmentDate;
            appointment.AppointmentStatusId = appointmentDto.AppointmentStatusId;
            appointment.EditDateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(appointment.Id);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null || !appointment.IsActive)
            {
                return false;
            }
            appointment.IsActive = false;
            appointment.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Update status of expired appointments from "Planned" to "Unprocessed"
        public async Task UpdateExpiredAppointmentsStatusAsync()
        {
            var plannedStatusId = await _context.AppointmentsStatuses
                .Where(s => s.StatusName == "Planned" && s.IsActive)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            var unprocessedStatusId = await _context.AppointmentsStatuses
                .Where(s => s.StatusName == "Unprocessed" && s.IsActive)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            var expiredAppointments = await _context.Appointments
                .Where(a => a.IsActive
                         && a.AppointmentStatusId == plannedStatusId
                         && a.AppointmentDate < DateTime.Now)
                .ToListAsync();

            if (expiredAppointments.Any())
            {
                foreach (var app in expiredAppointments)
                {
                    app.AppointmentStatusId = unprocessedStatusId;
                    app.EditDateTime = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }
        }

        // Get unprocessed appointments by doctor id
        public async Task<UnprocessedAppointmentsDto> GetUnprocessedAppointmentsByDoctorIdAsync(int doctorId)
        {
            var unprocessedStatusId = await _context.AppointmentsStatuses
                .Where(s => s.StatusName == "Unprocessed" && s.IsActive)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.AppointmentStatus)
                .Include(a => a.AppointmentType)
                .Where(a => a.DoctorId == doctorId
                         && a.AppointmentStatusId == unprocessedStatusId
                         && a.IsActive)
                .ToListAsync();
            var appointmentDtos = appointments.Select(ToDto);
            var result = new UnprocessedAppointmentsDto
            {
                NumberOfUnprocessedAppointments = appointmentDtos.Count(),
                UnprocessedAppointments = appointmentDtos.ToList()
            };
            return result;

        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.AppointmentStatus)
                .Include(a => a.AppointmentType)
                .Where(a => a.PatientId == patientId && a.IsActive)
                .ToListAsync();
            return appointments.Select(ToDto);
        }
        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorIdAsync(int doctorId, DateTime? date)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.AppointmentStatus)
                .Include(a => a.AppointmentType)
                .Where(a => a.DoctorId == doctorId && a.IsActive);

            if (date.HasValue)
            {
                var searchDate = date.Value.Date;
                query = query.Where(a => a.AppointmentDate.Date == searchDate);
            }

            var appointments = await query.ToListAsync();

            return appointments.Select(ToDto);
        }
        public async Task<bool> UpdateAppointmentStatus(int appointmentId, int statusId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null || !appointment.IsActive)
            {
                throw new KeyNotFoundException("Appointment not found");
            }
            appointment.AppointmentStatusId = statusId;
            appointment.EditDateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        private static AppointmentDto ToDto(Appointment appointment) =>
            new()
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentTypeId = appointment.AppointmentTypeId,
                AppointmentStatusId = appointment.AppointmentStatusId,
                AppointmentTypeName = appointment.AppointmentType.Name,
                PatientName = appointment.Patient.FirstName,
                PatientSurname = appointment.Patient.LastName,
                DoctorName = appointment.Doctor.FirstName,
                DoctorSurname = appointment.Doctor.LastName,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentStatusName = appointment.AppointmentStatus.StatusName,
            };
        private async Task ValidateAppointmentAsync(NewAppointmentDto dto)
        {
            // 1. Sprawdzenie zajętości terminu u lekarza
            bool isSlotOccupied = await _context.Appointments
                .AnyAsync(a => a.DoctorId == dto.DoctorId
                            && a.AppointmentDate == dto.AppointmentDate
                            && a.IsActive);

            if (isSlotOccupied)
            {
                throw new InvalidOperationException("Ten termin jest już zarezerwowany u wybranego lekarza.");
            }

            // 2. Sprawdzenie, czy pacjent nie ma innej wizyty w tym samym czasie
            bool isPatientBusy = await _context.Appointments
                .AnyAsync(a => a.PatientId == dto.PatientId
                            && a.AppointmentDate == dto.AppointmentDate
                            && a.IsActive);

            if (isPatientBusy)
            {
                throw new InvalidOperationException("Pacjent posiada już inną wizytę zarezerwowaną na tę godzinę.");
            }
        }
    }
}
