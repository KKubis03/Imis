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
    using Microsoft.EntityFrameworkCore;
    using SelectPdf;

    public class AppointmentService :
        BaseService<Appointment, AppointmentDto, AppointmentSummaryDto, NewAppointmentDto, EditAppointmentDto, AppointmentQueryParameters, LookupDto>
    {
        protected readonly TemplateService _docTemplateService;

        protected readonly DoctorService _doctorService;

        protected readonly PatientService _patientService;

        protected readonly PriceListService _priceListService;

        protected readonly SettingService _settingService;

        public AppointmentService(
            MyDbContext dbContext, 
            TemplateService docTemplateService, 
            DoctorService doctorService, 
            PatientService patientService, 
            PriceListService priceListService,
            SettingService settingService)
        : base(dbContext)
        {
            _docTemplateService = docTemplateService;
            _doctorService = doctorService;
            _patientService = patientService;
            _priceListService = priceListService;
            _settingService = settingService;
        }

        public override async Task<ServiceResult<AppointmentDto>> GetByIdAsync(int appointmentId)
        {
            try
            {
                var dto = await _context.Appointments
                    .Where(appointment => appointment.Id == appointmentId && appointment.IsActive)
                    .Select(appointment => new AppointmentDto
                    {
                        Id = appointment.Id,
                        AppointmentTypeId = appointment.AppointmentTypeId,
                        Patient = new PatientDto
                        {
                            Id = appointment.Patient.Id,
                            FirstName = appointment.Patient.FirstName,
                            LastName = appointment.Patient.LastName,
                            Pesel = appointment.Patient.Pesel,
                            DateOfBirth = appointment.Patient.DateOfBirth,
                            Gender = appointment.Patient.Gender,
                            Email = appointment.Patient.Email,
                            PhoneNumber = appointment.Patient.PhoneNumber
                        },
                        Doctor = new DoctorDto
                        {
                            Id = appointment.Doctor.Id,
                            FirstName = appointment.Doctor.FirstName,
                            LastName = appointment.Doctor.LastName,
                            SpecializationId = appointment.Doctor.SpecializationId,
                            SpecializationName = appointment.Doctor.Specialization.Name,
                            LicenseNumber = appointment.Doctor.LicenseNumber,
                            DepartmentId = appointment.Doctor.DepartmentId,
                            DepartmentName = appointment.Doctor.Department.Name,
                            Email = appointment.Doctor.Email,
                            PhoneNumber = appointment.Doctor.PhoneNumber
                        },
                        AppointmentTypeName = appointment.AppointmentType.Name,
                        AppointmentDate = appointment.AppointmentDate,
                        AppointmentStatusName = appointment.AppointmentStatus.StatusName,
                        UnitPrice = appointment.UnitPrice ?? 0,
                        Details = appointment.AppointmentDetails == null ? null : new AppointmentDetailsDto
                        {
                            Id = appointment.AppointmentDetails.Id,
                            AppointmentId = appointment.Id,
                            Notes = appointment.AppointmentDetails.Notes,
                            Diagnosis = appointment.AppointmentDetails.Diagnosis,
                            Recommendations = appointment.AppointmentDetails.Recommendations
                        },
                        InvoiceId = _context.Invoices
                            .Where(invoice => invoice.AppointmentId == appointment.Id && invoice.IsActive)
                            .Select(invoice => (int?)invoice.Id)
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure($"Appointment with ID {appointmentId} not found.");
                }

                if (dto.UnitPrice == 0)
                {
                    dto.UnitPrice = await _context.PriceLists
                        .Where(p => p.AppointmentTypeId == dto.AppointmentTypeId && p.IsActive)
                        .Select(p => p.Price)
                        .FirstOrDefaultAsync();
                }

                return ServiceResult<AppointmentDto>
                    .Ok(dto, "Appointment retrieved successfullly.");
            }
            catch (Exception ex)
            {
                return ServiceResult<AppointmentDto>
                    .Failure("An error occurred while retrieving the appointment data.");
            }
        }

        public override async Task<ServiceResult<PagedResult<AppointmentSummaryDto>>> GetAllPagedAsync(AppointmentQueryParameters parameters)
        {
            try
            {
                var query = _context.Appointments
                    .Where(a => a.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(appointment =>
                        appointment.Patient.FirstName.Contains(search) ||
                        appointment.Patient.LastName.Contains(search) ||
                        appointment.Doctor.FirstName.Contains(search) ||
                        appointment.Doctor.LastName.Contains(search));
                }

                if (parameters.StatusId.HasValue)
                {
                    query = query.Where(appointment => appointment.AppointmentStatusId == parameters.StatusId.Value);
                }

                if (parameters.TypeId.HasValue)
                {
                    query = query.Where(appointment => appointment.AppointmentTypeId == parameters.TypeId.Value);
                }

                if (parameters.Date.HasValue)
                {
                    var date = parameters.Date.Value;
                    query = query.Where(appointment =>
                        appointment.AppointmentDate >= date.ToDateTime(TimeOnly.MinValue) &&
                        appointment.AppointmentDate < date.AddDays(1).ToDateTime(TimeOnly.MinValue));
                }

                if (parameters.PatientId.HasValue)
                {
                    query = query.Where(appointment => appointment.PatientId == parameters.PatientId.Value);
                }

                if (parameters.DoctorId.HasValue)
                {
                    query = query.Where(appointment => appointment.DoctorId == parameters.DoctorId.Value);
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "date" => isDesc ? query.OrderByDescending(appointment => appointment.AppointmentDate) : 
                            query.OrderBy(appointment => appointment.AppointmentDate),
                        "patient" => isDesc ? query.OrderByDescending(appointment => appointment.Patient.LastName) : 
                            query.OrderBy(appointment => appointment.Patient.LastName),
                        "doctor" => isDesc ? query.OrderByDescending(appointment => appointment.Doctor.LastName) : 
                            query.OrderBy(appointment => appointment.Doctor.LastName),
                        "type" => isDesc ? query.OrderByDescending(appointment => appointment.AppointmentType.Name) : 
                            query.OrderBy(appointment => appointment.AppointmentType.Name),
                        "status" => isDesc ? query.OrderByDescending(appointment => appointment.AppointmentStatus.StatusName) : 
                            query.OrderBy(appointment => appointment.AppointmentStatus.StatusName),
                        _ => query.OrderByDescending(a => a.Id)
                    };
                }
                else
                {
                    query = query.OrderByDescending(appointment => appointment.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(appointment => new AppointmentSummaryDto
                    {
                        Id = appointment.Id,
                        PatientId = appointment.PatientId,
                        DoctorId = appointment.DoctorId,
                        AppointmentTypeName = appointment.AppointmentType.Name,
                        PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                        DoctorFullName = appointment.Doctor.FirstName + " " + appointment.Doctor.LastName,
                        AppointmentDate = appointment.AppointmentDate,
                        AppointmentStatusName = appointment.AppointmentStatus.StatusName,
                        InvoiceId = _context.Invoices
                            .Where(invoice => invoice.AppointmentId == appointment.Id && invoice.IsActive)
                            .Select(invoice => (int?)invoice.Id)
                            .FirstOrDefault()
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<AppointmentSummaryDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<AppointmentSummaryDto>>
                    .Ok(pagedResult, "Appointments retrieved successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<PagedResult<AppointmentSummaryDto>>
                    .Failure("An error occurred while retrieving the appointments.");
            }
        }

        public override async Task<ServiceResult<AppointmentDto>> CreateAsync(NewAppointmentDto newAppointmentDto)
        {
            try
            {
                bool isSlotOccupied = await _context.Appointments
                    .AnyAsync(appointment => appointment.DoctorId == newAppointmentDto.DoctorId
                                && appointment.AppointmentDate == newAppointmentDto.AppointmentDate
                                && appointment.IsActive
                                && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName);

                if (isSlotOccupied)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure("This slot is occupied.");
                }

                bool isPatientBusy = await _context.Appointments
                    .AnyAsync(appointment => appointment.PatientId == newAppointmentDto.PatientId
                                && appointment.AppointmentDate == newAppointmentDto.AppointmentDate
                                && appointment.IsActive
                                && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName);

                if (isPatientBusy)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure("Patient has already appointment at this time.");
                }

                var plannedStatusId = await _context.AppointmentsStatuses
                    .Where(status => status.StatusName == DefaultSettingsKeys.AppointmentPlannedStatusName && status.IsActive)
                    .Select(status => status.Id)
                    .FirstOrDefaultAsync();

                var unitPrice = await _priceListService.GetPriceByAppointmentTypeIdAsync(newAppointmentDto.AppointmentTypeId.Value);

                var appointment = new Appointment
                {
                    PatientId = newAppointmentDto.PatientId.Value,
                    DoctorId = newAppointmentDto.DoctorId.Value,
                    AppointmentDate = newAppointmentDto.AppointmentDate.Value,
                    AppointmentTypeId = newAppointmentDto.AppointmentTypeId.Value,
                    AppointmentStatusId = plannedStatusId,
                    UnitPrice = unitPrice.Data,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return await GetByIdAsync(appointment.Id);
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentDto>
                    .Failure("An error occurred while creating the appointment.");
            }
        }

        public override async Task<ServiceResult<AppointmentDto>> UpdateAsync(EditAppointmentDto editAppointmentDto)
        {
            try
            {
                bool isSlotOccupied = await _context.Appointments
                    .AnyAsync(appointment => appointment.DoctorId == editAppointmentDto.DoctorId
                                && appointment.AppointmentDate == editAppointmentDto.AppointmentDate
                                && appointment.IsActive
                                && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName
                                && appointment.Id != editAppointmentDto.Id);

                if (isSlotOccupied)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure("This slot is occupied.");
                }

                bool isPatientBusy = await _context.Appointments
                    .AnyAsync(appointment => appointment.PatientId == editAppointmentDto.PatientId
                                && appointment.AppointmentDate == editAppointmentDto.AppointmentDate
                                && appointment.IsActive
                                && appointment.AppointmentStatus.StatusName != DefaultSettingsKeys.AppointmentCancelledStatusName
                                && appointment.Id != editAppointmentDto.Id);

                if (isPatientBusy)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure("Patient has already appointment at this time.");
                }

                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(appointment => appointment.Id == editAppointmentDto.Id && appointment.IsActive);

                if (appointment == null)
                {
                    return ServiceResult<AppointmentDto>
                        .Failure("Update failed: Appointment was not found.");
                }

                appointment.PatientId = editAppointmentDto.PatientId;
                appointment.DoctorId = editAppointmentDto.DoctorId;
                appointment.AppointmentTypeId = editAppointmentDto.AppointmentTypeId;
                appointment.AppointmentDate = editAppointmentDto.AppointmentDate;
                appointment.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return await GetByIdAsync(appointment.Id);
            }
            catch (Exception)
            {
                return ServiceResult<AppointmentDto>
                    .Failure("An error occurred while updating the appointment.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(appointment => appointment.Id == id && appointment.IsActive);

                if (appointment == null)
                {
                    return ServiceResult
                        .Failure("Delete failed: Appointment was not found.");
                }

                appointment.IsActive = false;
                appointment.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Appointment has been deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the appointment.");
            }
        }

        public async Task UpdateExpiredAppointmentsStatusAsync()
        {
            var unprocessedStatusIds = await _context.AppointmentsStatuses
                .Where(status => status.StatusName == DefaultSettingsKeys.AppointmentPlannedStatusName ||
                status.StatusName == DefaultSettingsKeys.AppointmentInprogressStatusName &&
                status.IsActive)
                .Select(status => status.Id)
                .ToListAsync();

            var unprocessedStatusId = await _context.AppointmentsStatuses
                .Where(status => status.StatusName == DefaultSettingsKeys.AppointmentUnprocessedStatusName && status.IsActive)
                .Select(status => status.Id)
                .FirstOrDefaultAsync();

            var expiredAppointments = await _context.Appointments
                .Where(appointment => appointment.IsActive
                         && unprocessedStatusIds.Contains(appointment.AppointmentStatusId)
                         && appointment.AppointmentDate < DateTime.Now)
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

        public async Task<ServiceResult<UnprocessedAppointmentsDto>> GetUnprocessedAppointmentsIdsByDoctorIdAsync(int doctorId)
        {
            try
            {
                var unprocessedStatusId = await _context.AppointmentsStatuses
                    .Where(status => status.StatusName == DefaultSettingsKeys.AppointmentUnprocessedStatusName && status.IsActive)
                    .Select(status => status.Id)
                    .FirstOrDefaultAsync();

                if (unprocessedStatusId == 0)
                {
                    return ServiceResult<UnprocessedAppointmentsDto>
                        .Failure("Unprocessed status found.");
                }

                var appointments = await _context.Appointments
                    .Where(appointment => appointment.DoctorId == doctorId
                             && appointment.AppointmentStatusId == unprocessedStatusId
                             && appointment.IsActive)
                    .Select(unprocessedAppointment => new UnprocessedAppointmentDto
                    {
                        Id = unprocessedAppointment.Id,
                        AppointmentDate = unprocessedAppointment.AppointmentDate
                    })
                    .OrderBy(appointment => appointment.AppointmentDate)
                    .ToListAsync();
            
                var result = new UnprocessedAppointmentsDto
                {
                    NumberOfUnprocessedAppointments = appointments.Count(),
                    UnprocessedAppointments = appointments.ToList()
                };

                return ServiceResult<UnprocessedAppointmentsDto>.Ok(result, "Unprocessed appointments retrieved sucessfully.");
            }
            catch (Exception)
            {
                return ServiceResult<UnprocessedAppointmentsDto>
                    .Failure("An error occurred while retrieving unprocessed appointments.");
            }
        }

        public async Task<ServiceResult<List<AppointmentSummaryDto>>> GetAppointmentsByDoctorIdAsync(int doctorId, DateTime? date)
        {
            try
            {
                var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == doctorId && d.IsActive);
                if (!doctorExists)
                {
                    return ServiceResult<List<AppointmentSummaryDto>>
                        .Failure($"Doctor with ID {doctorId} not found.");
                }

                var query = _context.Appointments
                    .Where(appointment => appointment.DoctorId == doctorId && appointment.IsActive);

                if (date.HasValue)
                {
                    var searchDate = date.Value.Date;
                    query = query.Where(a => a.AppointmentDate.Date == searchDate);
                }

                var appointments = await query
                    .Select(appointment => new AppointmentSummaryDto
                    {
                        Id = appointment.Id,
                        PatientId = appointment.PatientId,
                        DoctorId = appointment.DoctorId,
                        AppointmentTypeName = appointment.AppointmentType.Name,
                        PatientFullName = appointment.Patient.FirstName + " " + appointment.Patient.LastName,
                        DoctorFullName = appointment.Doctor.FirstName + " " + appointment.Doctor.LastName,
                        AppointmentDate = appointment.AppointmentDate,
                        AppointmentStatusName = appointment.AppointmentStatus.StatusName,
                        InvoiceId = _context.Invoices
                            .Where(invoice => invoice.AppointmentId == appointment.Id && invoice.IsActive)
                            .Select(invoice => (int?)invoice.Id)
                            .FirstOrDefault()
                    })
                    .OrderBy(a => a.AppointmentDate)
                    .ToListAsync();

                return ServiceResult<List<AppointmentSummaryDto>>
                    .Ok(appointments, $"Successfully retrieved {appointments.Count} appointments for the specified doctor.");
            }
            catch (Exception)
            {
                return ServiceResult<List<AppointmentSummaryDto>>
                    .Failure("An error occurred while fetching doctor's appointments.");
            }
        }

        public async Task<ServiceResult> UpdateAppointmentStatus(int appointmentId, string statusName)
        {
            try
            {
                int statusId = await _context.AppointmentsStatuses
                    .Where(status => status.StatusName == statusName && status.IsActive)
                    .Select(status => status.Id)
                    .FirstOrDefaultAsync();

                if (statusId == 0)
                {
                    return ServiceResult
                        .Failure("Status not found.");
                }

                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(appointment => appointment.Id == appointmentId && appointment.IsActive);

                if (appointment == null)
                {
                    return ServiceResult
                        .Failure("Appointment not found.");
                }

                appointment.AppointmentStatusId = statusId;
                appointment.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult.Ok("Appointment status updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while updating the appointment status.");
            }
        }

        public async Task<ServiceResult<byte[]>> GeneratePdfAsync(int appointmentId)
        {
            try
            {
                var defaultAppointmentCardTemplate = await _settingService
                    .GetByKeyAsync(DefaultSettingsKeys.DefaultAppointmentCardTemplate);

                if (string.IsNullOrEmpty(defaultAppointmentCardTemplate.Data))
                {
                    return ServiceResult<byte[]>
                        .Failure("Default Template not found. Make sure INFORMATION_CARD_TEMPLATE key setting is set");
                }

                var htmlTemplate = await _docTemplateService.GetHtmlContentByCodeAsync(defaultAppointmentCardTemplate.Data);

                if (string.IsNullOrEmpty(htmlTemplate.Data))
                {
                    return ServiceResult<byte[]>
                        .Failure("HTML template not found.");
                }

                var appointment = await GetByIdAsync(appointmentId);

                if (appointment == null || !appointment.Success || appointment.Data == null)
                {
                    return ServiceResult<byte[]>
                        .Failure("Appointment not found.");
                }

                if (appointment.Data.AppointmentStatusName != DefaultSettingsKeys.AppointmentCompletedStatusName)
                {
                    return ServiceResult<byte[]>
                        .Failure($"To generate PDF appointment must be {DefaultSettingsKeys.AppointmentCompletedStatusName} first.");
                }

                string finalHtml = htmlTemplate.Data;

                finalHtml = finalHtml
                    .Replace("{CompanyName}", "IMIS")
                    .Replace("{ClinicName}", "IMIS")
                    .Replace("{CompanyAddress}", "Adres 123")
                    .Replace("{CompanyTaxId}", "TAX ID")
                    .Replace("{CompanyEmail}", "Email@email.com")
                    .Replace("{CompanyPhoneNr}", "123321123")
                    .Replace("{DateOfPrint}", DateTime.Now.ToString("dd.MM.yyyy HH:mm"))
                    .Replace("{PatientFullName}", appointment.Data.Patient.FirstName + appointment.Data.Patient.LastName)
                    .Replace("{PatientGender}", appointment.Data.Patient.Gender)
                    .Replace("{PatientPesel}", appointment.Data.Patient.Pesel)
                    .Replace("{PatientPhoneNr}", appointment.Data.Patient.PhoneNumber)
                    .Replace("{PatientAddress}", appointment.Data.Patient.Email)
                    .Replace("{AppointmentType}", appointment.Data.AppointmentTypeName)
                    .Replace("{AppointmentDateTime}", appointment.Data.AppointmentDate.ToString("dd.MM.yyyy HH:mm"))
                    .Replace("{AppointmentNotes}", appointment.Data.Details.Notes)
                    .Replace("{AppointmentDiagnosis}", appointment.Data.Details.Diagnosis)
                    .Replace("{AppointmentRecommendations}", appointment.Data.Details.Recommendations)
                    .Replace("{DoctorFullName}", appointment.Data.Doctor.FirstName + appointment.Data.Doctor.LastName)
                    .Replace("{DoctorSpecialization}", appointment.Data.Doctor.SpecializationName)
                    .Replace("{DoctorDepartment}", appointment.Data.Doctor.DepartmentName)
                    .Replace("{DoctorLicenseNr}", appointment.Data.Doctor.LicenseNumber)
                    .Replace("{PatientDateOfBirth}", appointment.Data.Patient.DateOfBirth.ToString("dd.MM.yyyy"));


                HtmlToPdf converter = new HtmlToPdf();

                converter.Options.WebPageFixedSize = false;
                converter.Options.InternalLinksEnabled = false;
                converter.Options.ExternalLinksEnabled = false;
                converter.Options.MinPageLoadTime = 0;
                converter.Options.MaxPageLoadTime = 30;
                converter.Options.PdfPageSize = PdfPageSize.A4;
                converter.Options.MarginLeft = 15;
                converter.Options.MarginRight = 15;
                converter.Options.MarginTop = 15;
                converter.Options.MarginBottom = 15;

                PdfDocument doc = converter.ConvertHtmlString(finalHtml);
                byte[] pdfBytes = doc.Save();
                doc.Close();

                return ServiceResult<byte[]>.Ok(pdfBytes, "Appointment card generated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>
                    .Failure("An error occurred while generating the PDF.");
            }
        }
    }
}
