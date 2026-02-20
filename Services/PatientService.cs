namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Constants;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.DTOs;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class PatientService :
        BaseService<Patient, PatientDto, PatientDto, NewPatientDto, EditPatientDto, PatientQueryParameters, LookupDto>
    {
        private readonly UserManager<IdentityUser> _userManager;

        public PatientService(MyDbContext dbContext, UserManager<IdentityUser> userManager) : base(dbContext)
        {
            _userManager = userManager;
        }

        public override async Task<ServiceResult<PatientDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Patients
                    .Where(patient => patient.Id == id && patient.IsActive)
                    .Select(patient => new PatientDto
                    {
                        Id = patient.Id,
                        FirstName = patient.FirstName,
                        LastName = patient.LastName,
                        Pesel = patient.Pesel,
                        DateOfBirth = patient.DateOfBirth,
                        Gender = patient.Gender,
                        Email = patient.Email,
                        PhoneNumber = patient.PhoneNumber
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<PatientDto>
                        .Failure("Patient not found.");
                }

                return ServiceResult<PatientDto>
                    .Ok(dto, "Patient retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PatientDto>
                    .Failure("An error occurred while retrieving the patient.");
            }
        }

        public override async Task<ServiceResult<PagedResult<PatientDto>>> GetAllPagedAsync(PatientQueryParameters parameters)
        {
            try
            {
                var query = _context.Patients.Where(patient => patient.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(patient =>
                        patient.FirstName.Contains(search) ||
                        patient.LastName.Contains(search) ||
                        patient.Pesel.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(parameters.Gender))
                {
                    query = query.Where(patient => patient.Gender == parameters.Gender);
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "firstname" => isDesc ? query.OrderByDescending(patient => patient.FirstName) : query.OrderBy(patient => patient.FirstName),
                        "lastname" => isDesc ? query.OrderByDescending(patient => patient.LastName) : query.OrderBy(patient => patient.LastName),
                        "dateofbirth" => isDesc ? query.OrderByDescending(patient => patient.DateOfBirth) : query.OrderBy(patient => patient.DateOfBirth),
                        "pesel" => isDesc ? query.OrderByDescending(patient => patient.Pesel) : query.OrderBy(patient => patient.Pesel),
                        "email" => isDesc ? query.OrderByDescending(patient => patient.Email) : query.OrderBy(patient => patient.Email),
                        _ => query.OrderBy(d => d.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(d => d.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(patient => new PatientDto 
                    {
                        Id = patient.Id,
                        FirstName = patient.FirstName,
                        LastName = patient.LastName,
                        Pesel = patient.Pesel,
                        DateOfBirth = patient.DateOfBirth,
                        Gender = patient.Gender,
                        Email = patient.Email,
                        PhoneNumber = patient.PhoneNumber
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<PatientDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<PatientDto>>
                    .Ok(pagedResult, "Patients retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<PatientDto>>
                    .Failure("An error occurred while retrieving patients.");
            }
        }

        public override async Task<ServiceResult<PatientDto>> CreateAsync(NewPatientDto newPatientDto)
        {
            var emailExists = await _context.Patients
                .AnyAsync(patient => patient.Email == newPatientDto.Email && patient.IsActive);

            if (emailExists)
            {
                return ServiceResult<PatientDto>
                    .Failure($"Patient with email '{newPatientDto.Email}' already exists.");
            }

            var peselExists = await _context.Patients
                .AnyAsync(patient => patient.Pesel == newPatientDto.Pesel && patient.IsActive);

            if (peselExists)
            {
                return ServiceResult<PatientDto>
                    .Failure($"Patient with PESEL '{newPatientDto.Pesel}' is already registered.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var emailParts = newPatientDto.Email.Split('@');

                if (emailParts.Length < 2) return ServiceResult<PatientDto>
                        .Failure("Invalid email format.");

                var user = new IdentityUser
                {
                    UserName = newPatientDto.Email,
                    Email = newPatientDto.Email,
                    EmailConfirmed = true
                };

                var password = $"P{emailParts[0]}1234$";

                var identityResult = await _userManager.CreateAsync(user, password);

                if (!identityResult.Succeeded)
                {
                    var errors = string.Join("; ", identityResult.Errors.Select(e => e.Description));
                    return ServiceResult<PatientDto>
                        .Failure($"User account creation failed: {errors}");
                }

                var roleResult = await _userManager.AddToRoleAsync(user, "Patient");

                if (!roleResult.Succeeded)
                {
                    return ServiceResult<PatientDto>
                        .Failure("Failed to assign 'Patient' role.");
                }

                var patient = new Patient
                {
                    FirstName = newPatientDto.FirstName,
                    LastName = newPatientDto.LastName,
                    Pesel = newPatientDto.Pesel,
                    DateOfBirth = newPatientDto.DateOfBirth,
                    Gender = newPatientDto.Gender,
                    Email = newPatientDto.Email,
                    PhoneNumber = newPatientDto.PhoneNumber,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true,
                    UserId = user.Id
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var resultDto = new PatientDto
                {
                    Id = patient.Id,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    Pesel = patient.Pesel,
                    DateOfBirth = patient.DateOfBirth,
                    Gender = patient.Gender,
                    Email = patient.Email,
                    PhoneNumber = patient.PhoneNumber
                };

                return ServiceResult<PatientDto>
                    .Ok(resultDto, $"Patient '{newPatientDto.FirstName} {newPatientDto.LastName}' created successfully.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ServiceResult<PatientDto>
                    .Failure("An unexpected error occurred while creating the patient record.");
            }
        }

        public override async Task<ServiceResult<PatientDto>> UpdateAsync(EditPatientDto editPatientDto)
        {
            try
            {
                var emailExists = await _context.Patients
                    .AnyAsync(patient => patient.Email == editPatientDto.Email && patient.Id != editPatientDto.Id && patient.IsActive);

                if (emailExists)
                {
                    return ServiceResult<PatientDto>
                        .Failure($"Another patient with email '{editPatientDto.Email}' already exists.");
                }

                var peselExists = await _context.Patients
                    .AnyAsync(patient => patient.Pesel == editPatientDto.Pesel && patient.Id != editPatientDto.Id && patient.IsActive);

                if (peselExists)
                {
                    return ServiceResult<PatientDto>
                        .Failure($"Another patient with PESEL '{editPatientDto.Pesel}' is already registered.");
                }

                var patient = await _context.Patients
                    .FirstOrDefaultAsync(patient => patient.Id == editPatientDto.Id && patient.IsActive);

                if (patient == null)
                {
                    return ServiceResult<PatientDto>
                        .Failure("Patient not found.");
                }

                patient.FirstName = editPatientDto.FirstName;
                patient.LastName = editPatientDto.LastName;
                patient.DateOfBirth = editPatientDto.DateOfBirth;
                patient.Gender = editPatientDto.Gender;
                patient.Pesel = editPatientDto.Pesel;
                patient.PhoneNumber = editPatientDto.PhoneNumber;
                patient.Email = editPatientDto.Email;
                patient.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new PatientDto
                {
                    Id = patient.Id,
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    Pesel = patient.Pesel,
                    DateOfBirth = patient.DateOfBirth,
                    Gender = patient.Gender,
                    Email = patient.Email,
                    PhoneNumber = patient.PhoneNumber
                };

                return ServiceResult<PatientDto>
                    .Ok(resultDto, $"Patient '{editPatientDto.FirstName} {editPatientDto.LastName}' updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PatientDto>
                    .Failure("An error occurred while updating the patient.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(patient => patient.Id == id && patient.IsActive);

                if (patient == null)
                {
                    return ServiceResult<PatientDto>
                        .Failure("Patient not found.");
                }

                var user = await _userManager.FindByIdAsync(patient.UserId);

                if (user == null)
                {
                    return ServiceResult<PatientDto>
                        .Failure("Associated user account not found.");
                }

                var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

                patient.IsActive = false;
                patient.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok($"Patient '{patient.FirstName} {patient.LastName}' deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the patient.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.Patients
                 .Where(patient=> patient.IsActive)
                 .Select(patient => new LookupDto
                 {
                     Id = patient.Id,
                     DisplayName = patient.FirstName + " " + patient.LastName +  " (" + patient.Email + ")"
                 })
                 .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Patient lookup data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while fetching patient lookup data.");
            }
        }

        public async Task<ServiceResult<PatientDashboardDto>> GetPatientDashboardDataAsync(int patientId)
        {
            try
            {
                var now = DateTime.UtcNow;

                var pastAppointments = await _context.Appointments
                    .Include(appointment => appointment.AppointmentStatus)
                    .Include(appointment => appointment.Doctor)
                    .Where(appointment => appointment.PatientId == patientId && appointment.AppointmentDate < now && appointment.IsActive)
                    .OrderByDescending(a => a.AppointmentDate)
                    .Take(3)
                    .Select(appointment => new AppointmentSummaryDto
                    {
                        Id = appointment.Id,
                        PatientId = appointment.PatientId,
                        PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                        DoctorId = appointment.DoctorId,
                        AppointmentTypeName = appointment.AppointmentType.Name,
                        DoctorFullName = appointment.Doctor.FirstName + " " + appointment.Doctor.LastName,
                        AppointmentStatusName = appointment.AppointmentStatus.StatusName,
                        AppointmentDate = appointment.AppointmentDate,
                        InvoiceId = _context.Invoices
                            .Where(invoice => invoice.AppointmentId == appointment.Id && invoice.IsActive)
                            .Select(invoice => (int?)invoice.Id)
                            .FirstOrDefault()
                    })
                    .ToListAsync();

                var upcomingAppointment = await _context.Appointments
                    .Include(appointment => appointment.AppointmentStatus)
                    .Include(appointment => appointment.Doctor)
                    .Where(appointment => appointment.PatientId == patientId
                             && appointment.AppointmentDate >= now
                             && appointment.IsActive
                             && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName)
                    .OrderBy(appointment => appointment.AppointmentDate)
                    .Select(appointment => new AppointmentSummaryDto
                    {
                        Id = appointment.Id,
                        PatientId = appointment.PatientId,
                        PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                        DoctorId = appointment.DoctorId,
                        AppointmentTypeName = appointment.AppointmentType.Name,
                        DoctorFullName = appointment.Doctor.FirstName + " " + appointment.Doctor.LastName,
                        AppointmentStatusName = appointment.AppointmentStatus.StatusName,
                        AppointmentDate = appointment.AppointmentDate,
                    })
                    .FirstOrDefaultAsync();

                var statsQuery = _context.Appointments
                    .Where(appointment => appointment.PatientId == patientId && appointment.IsActive);

                int total = await statsQuery
                    .CountAsync();

                int cancelled = await statsQuery
                    .CountAsync(appointment => appointment.AppointmentStatus.StatusName == DefaultSettingsKeys.AppointmentCancelledStatusName);

                int upcomingCount = await statsQuery
                    .CountAsync(appointment => appointment.AppointmentDate >= now
                    && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName);

                decimal totalSum = await _context.Invoices
                    .Where(invoice => invoice.IsActive &&
                        invoice.Appointment.PatientId == patientId &&
                        invoice.Appointment.IsActive &&
                        invoice.InvoiceStatus.StatusName == DefaultSettingsKeys.InvoicePaidStatusName)
                    .SumAsync(invoice => invoice.TotalGross);

                var resultDto = new PatientDashboardDto
                {
                    PastAppoinments = pastAppointments,
                    UpcomingAppoinment = upcomingAppointment,
                    TotalAppointments = total,
                    CancelledAppointments = cancelled,
                    UpcomingAppointments = upcomingCount,
                    TotalSpent = totalSum.ToString()
                };

                return ServiceResult<PatientDashboardDto>
                    .Ok(resultDto, "Patient dashboard data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PatientDashboardDto>
                    .Failure("An error occurred while retrieving patient dashboard data.");
            }
        }
    }
}
