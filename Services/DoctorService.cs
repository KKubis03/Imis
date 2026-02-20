namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Constants;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class DoctorService :
        BaseService<Doctor, DoctorDto, DoctorDto, NewDoctorDto, EditDoctorDto, DoctorQueryParameters, LookupDto>
    {
        private readonly UserManager<IdentityUser> _userManager;

        public DoctorService(MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _userManager = userManager;
        }

        public override async Task<ServiceResult<DoctorDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Doctors
                    .Include(doctor => doctor.Specialization)
                    .Include(doctor => doctor.Department)
                    .Where(doctor => doctor.Id == id && doctor.IsActive)
                    .Select(doctor => new DoctorDto
                    {
                        Id = doctor.Id,
                        FirstName = doctor.FirstName,
                        LastName = doctor.LastName,
                        LicenseNumber = doctor.LicenseNumber,
                        SpecializationId = doctor.SpecializationId,
                        DepartmentId = doctor.DepartmentId,
                        SpecializationName = doctor.Specialization.Name,
                        DepartmentName = doctor.Department.Name,
                        PhoneNumber = doctor.PhoneNumber,
                        Email = doctor.Email
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<DoctorDto>
                        .Failure("Doctor not found.");
                }

                return ServiceResult<DoctorDto>
                    .Ok(dto, "Doctor retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorDto>
                    .Failure("An error occurred while retrieving the doctor.");
            }
        }

        public override async Task<ServiceResult<PagedResult<DoctorDto>>> GetAllPagedAsync(DoctorQueryParameters parameters)
        {
            try
            {
                var query = _context.Doctors
                    .Include(doctor => doctor.Specialization)
                    .Include(doctor => doctor.Department)
                    .Where(doctor => doctor.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(doctor =>
                        doctor.FirstName.Contains(search) ||
                        doctor.LastName.Contains(search) ||
                        doctor.Specialization.Name.Contains(search) ||
                        doctor.Department.Name.Contains(search) ||
                        doctor.Email.Contains(search));
                }

                if (parameters.SpecializationId.HasValue)
                {
                    query = query.Where(doctor => doctor.SpecializationId == parameters.SpecializationId.Value);
                }

                if (parameters.DepartmentId.HasValue)
                {
                    query = query.Where(doctor => doctor.DepartmentId == parameters.DepartmentId.Value);
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "firstname" => isDesc ? query.OrderByDescending(doctor => doctor.FirstName) :
                            query.OrderBy(doctor => doctor.FirstName),
                        "lastname" => isDesc ? query.OrderByDescending(doctor => doctor.LastName) :
                            query.OrderBy(doctor => doctor.LastName),
                        "specializationname" => isDesc ? query.OrderByDescending(doctor => doctor.Specialization.Name) :
                            query.OrderBy(doctor => doctor.Specialization.Name),
                        "departmentname" => isDesc ? query.OrderByDescending(doctor => doctor.Department.Name) :
                            query.OrderBy(doctor => doctor.Department.Name),
                        _ => query.OrderBy(doctor => doctor.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(doctor => doctor.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(doctor => new DoctorDto
                    {
                        Id = doctor.Id,
                        FirstName = doctor.FirstName,
                        LastName = doctor.LastName,
                        LicenseNumber = doctor.LicenseNumber,
                        SpecializationId = doctor.SpecializationId,
                        DepartmentId = doctor.DepartmentId,
                        SpecializationName = doctor.Specialization.Name,
                        DepartmentName = doctor.Department.Name,
                        PhoneNumber = doctor.PhoneNumber,
                        Email = doctor.Email
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<DoctorDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<DoctorDto>>
                    .Ok(pagedResult, "Doctors retrieved successfullly.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<DoctorDto>>
                    .Failure("An error occurred while retrieving the doctors.");
            }
        }

        public override async Task<ServiceResult<DoctorDto>> CreateAsync(NewDoctorDto newDoctorDto)
        {
            var emailExists = await _context.Doctors
                .AnyAsync(doctor => doctor.Email == newDoctorDto.Email && doctor.IsActive);

            if (emailExists)
            {
                return ServiceResult<DoctorDto>
                    .Failure($"Doctor with email '{newDoctorDto.Email}' already exists.");
            }

            var licenseExists = await _context.Doctors
                .AnyAsync(doctor => doctor.LicenseNumber == newDoctorDto.LicenseNumber && doctor.IsActive);

            if (licenseExists)
            {
                return ServiceResult<DoctorDto>
                    .Failure($"Doctor with license number '{newDoctorDto.LicenseNumber}' is already registered in the system.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var emailParts = newDoctorDto.Email.Split('@');

                if (emailParts.Length < 2)
                {
                    return ServiceResult<DoctorDto>
                        .Failure("Invalid email format.");
                }

                var user = new IdentityUser
                {
                    UserName = newDoctorDto.Email,
                    Email = newDoctorDto.Email,
                    EmailConfirmed = true
                };

                var password = $"D{emailParts[0]}1234$";

                var identityResult = await _userManager.CreateAsync(user, password);

                if (!identityResult.Succeeded)
                {
                    return ServiceResult<DoctorDto>.Failure("User account creation failed: " +
                        string.Join("; ", identityResult.Errors.Select(error => error.Description)));
                }

                var roleAssign = await _userManager.AddToRoleAsync(user, "Doctor");

                if (!roleAssign.Succeeded)
                {
                    return ServiceResult<DoctorDto>.Failure("Failed to assign 'Doctor' role.");
                }

                var doctor = new Doctor
                {
                    FirstName = newDoctorDto.FirstName,
                    LastName = newDoctorDto.LastName,
                    LicenseNumber = newDoctorDto.LicenseNumber,
                    SpecializationId = newDoctorDto.SpecializationId,
                    DepartmentId = newDoctorDto.DepartmentId,
                    PhoneNumber = newDoctorDto.PhoneNumber,
                    Email = newDoctorDto.Email,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true,
                    UserId = user.Id
                };

                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var doctorWithDetails = await _context.Doctors
                    .Include(doctor => doctor.Specialization)
                    .Include(doctor => doctor.Department)
                    .FirstOrDefaultAsync(doctor => doctor.Id == doctor.Id);

                var resultDto = new DoctorDto
                {
                    Id = doctorWithDetails.Id,
                    FirstName = doctorWithDetails.FirstName,
                    LastName = doctorWithDetails.LastName,
                    LicenseNumber = doctorWithDetails.LicenseNumber,
                    SpecializationId = doctorWithDetails.SpecializationId,
                    DepartmentId = doctorWithDetails.DepartmentId,
                    SpecializationName = doctorWithDetails.Specialization?.Name,
                    DepartmentName = doctorWithDetails.Department?.Name,
                    PhoneNumber = doctorWithDetails.PhoneNumber,
                    Email = doctorWithDetails.Email
                };

                return ServiceResult<DoctorDto>
                    .Ok(resultDto, $"Doctor '{doctor.FirstName} {doctor.LastName}' was created successfully.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return ServiceResult<DoctorDto>.Failure("An error occurred while creating the doctor record.");
            }
        }

        public override async Task<ServiceResult<DoctorDto>> UpdateAsync(EditDoctorDto editDoctorDto)
        {
            try
            {
                var emailExists = await _context.Doctors
                .AnyAsync(doctor => doctor.Email == editDoctorDto.Email && doctor.IsActive);

                if (emailExists)
                {
                    return ServiceResult<DoctorDto>
                        .Failure($"Doctor with email '{editDoctorDto.Email}' already exists.");
                }

                var licenseExists = await _context.Doctors
                    .AnyAsync(doctor => doctor.LicenseNumber == editDoctorDto.LicenseNumber && doctor.IsActive);

                if (licenseExists)
                {
                    return ServiceResult<DoctorDto>
                        .Failure($"Doctor with license number '{editDoctorDto.LicenseNumber}' is already registered in the system.");
                }

                var doctor = await _context.Doctors
                    .Include(doctor => doctor.Specialization)
                    .Include(doctor => doctor.Department)
                    .FirstOrDefaultAsync(doctor => doctor.Id == editDoctorDto.Id && doctor.IsActive);

                if (doctor == null)
                {
                    return ServiceResult<DoctorDto>
                        .Failure("Doctor not found.");
                }

                doctor.FirstName = editDoctorDto.FirstName;
                doctor.LastName = editDoctorDto.LastName;
                doctor.LicenseNumber = editDoctorDto.LicenseNumber;
                doctor.SpecializationId = editDoctorDto.SpecializationId;
                doctor.DepartmentId = editDoctorDto.DepartmentId;
                doctor.PhoneNumber = editDoctorDto.PhoneNumber;
                doctor.Email = editDoctorDto.Email;
                doctor.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new DoctorDto
                {
                    Id = doctor.Id,
                    FirstName = doctor.FirstName,
                    LastName = doctor.LastName,
                    LicenseNumber = doctor.LicenseNumber,
                    SpecializationId = doctor.SpecializationId,
                    DepartmentId = doctor.DepartmentId,
                    SpecializationName = doctor.Specialization?.Name,
                    DepartmentName = doctor.Department?.Name,
                    PhoneNumber = doctor.PhoneNumber,
                    Email = doctor.Email
                };

                return ServiceResult<DoctorDto>
                    .Ok(resultDto, "Doctor updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorDto>
                    .Failure("An error occurred while updating the doctor.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(doctor => doctor.Id == id && doctor.IsActive);

                if (doctor == null)
                {
                    return ServiceResult
                        .Failure("Doctor not found.");
                }

                var user = await _userManager.FindByIdAsync(doctor.UserId);

                if (user == null)
                {
                    return ServiceResult
                        .Failure("Associated user account not found.");
                }

                var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

                doctor.IsActive = false;
                doctor.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Doctor deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the doctor.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.Doctors
                    .Include(doctor => doctor.Specialization)
                    .Where(doctor => doctor.IsActive)
                    .Select(doctor => new LookupDto
                    {
                        Id = doctor.Id,
                        DisplayName = doctor.FirstName + " " + doctor.LastName + " - " + doctor.Specialization.Name
                    })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Doctors lookup retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while retrieving doctors lookup data.");
            }
        }

        public async Task<ServiceResult<DoctorDashboardDto>> GetDashboardStatsAsync(int DoctorId)
        {
            try
            {
                var doctorExists = await _context.Doctors
                    .AnyAsync(doctor => doctor.Id == DoctorId && doctor.IsActive);

                if (!doctorExists)
                {
                    return ServiceResult<DoctorDashboardDto>
                        .Failure("Doctor not found.");
                }

                DoctorDashboardDto dashboardData = new DoctorDashboardDto();

                dashboardData.WeeklyStats = await GetWeeklyStats(DoctorId);

                if (dashboardData.WeeklyStats == null || dashboardData.WeeklyStats.Count == 0)
                {
                    return ServiceResult<DoctorDashboardDto>
                        .Failure("No weekly appointment data available for the doctor.");
                }

                dashboardData.MonthlyStats = await GetMonthlyStats(DoctorId);

                if (dashboardData.MonthlyStats == null || dashboardData.MonthlyStats.Count == 0)
                {
                    return ServiceResult<DoctorDashboardDto>
                        .Failure("No monthly appointment data available for the doctor.");
                }

                return ServiceResult<DoctorDashboardDto>
                    .Ok(dashboardData, "Doctor dashboard data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<DoctorDashboardDto>
                    .Failure("An error occurred while retrieving the doctor's dashboard data.");
            }
        }

        public async Task<ServiceResult<AppointmentsProgressDto>> GetAppointmentsProgressAsync(int doctorId, StatsRangeEnum scope)
        {
            try
            {
                var doctorExists = await _context.Doctors
                    .AnyAsync(doctor => doctor.Id == doctorId && doctor.IsActive);

                if (!doctorExists)
                {
                    return ServiceResult<AppointmentsProgressDto>
                        .Failure("Doctor not found.");
                }

                var (startDate, endDate) = GetDateRange(scope);

                var appointmentsQuery = await _context.Appointments
                    .Where(a => a.DoctorId == doctorId
                             && a.AppointmentDate >= startDate
                             && a.AppointmentDate <= endDate)
                    .Select(a => new
                    {
                        a.PatientId,
                        Status = a.AppointmentStatus.StatusName
                    })
                    .ToListAsync();

                if (appointmentsQuery == null || appointmentsQuery.Count == 0)
                {
                    return ServiceResult<AppointmentsProgressDto>
                        .Failure("No appointment data available for the specified time range.");
                }

                int planned = appointmentsQuery.Count;
                int completed = appointmentsQuery.Count(a => a.Status == DefaultSettingsKeys.AppointmentCompletedStatusName);
                int cancelled = appointmentsQuery.Count(a => a.Status == DefaultSettingsKeys.AppointmentCancelledStatusName);
                int uniquePatients = appointmentsQuery.Select(a => a.PatientId).Distinct().Count();

                var resultDto = new AppointmentsProgressDto
                {
                    Planned = planned,
                    Completed = completed,
                    Remaining = cancelled,
                    Patients = uniquePatients
                };

                return ServiceResult<AppointmentsProgressDto>
                    .Ok(resultDto, "Appointments progress data retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentsProgressDto>
                    .Failure("An error occurred while retrieving appointments progress data.");
            }
        }

        private async Task<List<DoctorWeeklyStats>> GetWeeklyStats(int DoctorId)
        {
            var stats = new List<DoctorWeeklyStats>();

            var today = DateTime.UtcNow;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);

            for (int i = 0; i < 7; i++)
            {
                var day = startOfWeek.AddDays(i);
                var appointments = await _context.Appointments
                    .Include(a => a.AppointmentStatus)
                    .Where(a => a.DoctorId == DoctorId && a.AppointmentDate.Date == day.Date)
                    .ToListAsync();

                var completedCount = appointments
                    .Count(a => a.AppointmentStatus.StatusName == DefaultSettingsKeys.AppointmentCompletedStatusName);

                stats.Add(new DoctorWeeklyStats
                {
                    Day = day.ToString("ddd"),
                    Appointments = appointments.Count(),
                    Completed = completedCount
                });
            }

            return stats;
        }

        private async Task<List<DoctorMonthlyStats>> GetMonthlyStats(int doctorId)
        {
            var today = DateTime.UtcNow;
            var startDate = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate >= startDate)
                .Select(a => a.AppointmentDate) 
                .ToListAsync();

            var stats = new List<DoctorMonthlyStats>();

            for (int i = 0; i < 6; i++)
            {
                var currentMonthDate = startDate.AddMonths(i);

                var count = appointments.Count(a => a.Month == currentMonthDate.Month && a.Year == currentMonthDate.Year);

                stats.Add(new DoctorMonthlyStats
                {
                    Month = currentMonthDate.ToString("MMM"),
                    Appointments = count
                });
            }

            return stats;
        }

        private (DateTime Start, DateTime End) GetDateRange(StatsRangeEnum scope)
        {
            var now = DateTime.UtcNow;
            DateTime startDate;
            DateTime endDate;

            switch (scope)
            {
                case StatsRangeEnum.Day:
                    startDate = now.Date;
                    endDate = startDate.AddDays(1).AddTicks(-1);
                    break;
                case StatsRangeEnum.Week:
                    int diff = (7 + (now.DayOfWeek - DayOfWeek.Monday)) % 7;
                    startDate = now.Date.AddDays(-1 * diff);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case StatsRangeEnum.Month:
                    startDate = new DateTime(now.Year, now.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
                default:
                    startDate = now.Date;
                    endDate = startDate.AddDays(1).AddTicks(-1);
                    break;
            }

            return (startDate, endDate);
        }
    }
}
