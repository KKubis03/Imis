using System.Drawing;
using System.Security.Claims;
using Imis.Data.Models;
using Imis.Data.Models.Constants;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Imis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ImisController
    {
        protected readonly AppointmentService _appointmentService;

        private readonly UserManager<IdentityUser> _userManager;

        public AppointmentsController(MyDbContext dbContext ,AppointmentService appointmentService, UserManager<IdentityUser> userManager) : base(dbContext)
        {
            _appointmentService = appointmentService;
            _userManager = userManager;
        }

        [HttpPost]
        [Authorize(Roles = "Patient,Admin,Receptionist")]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> CreateAppointment([FromBody] NewAppointmentDto dto)
        {

            if (User.IsInRole("Patient"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwnRecord = await _context.Patients
                    .AnyAsync(patient => patient.Id == dto.PatientId && patient.UserId.ToString() == currentIdentityUserId);

                if (!isOwnRecord)
                {
                    return StatusCode(403, new ApiResponse<AppointmentDetailsDto>
                    {
                        Success = false,
                        Message = "Access denied: You can only schedule appointment for yourself."
                    });
                }
            }

            var result = await _appointmentService.CreateAsync(dto);

            return HandleResult(result);
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<ActionResult<ApiResponse<object>>> CompleteAppointment(int id)
        {
            if (User.IsInRole("Doctor"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == id
                    && appointment.Doctor.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only complete your own appointments."
                    });
                }
            }

            var result = await _appointmentService.UpdateAppointmentStatus(id, DefaultSettingsKeys.AppointmentCompletedStatusName);

            return HandleResult(result);
        }

        [HttpPatch("{id}/cancel")]
        [Authorize(Roles = "Patient, Admin, Receptionist")]
        public async Task<ActionResult<ApiResponse<object>>> CancelAppointment(int id)
        {
            if (User.IsInRole("Patient"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == id
                    && appointment.Patient.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<AppointmentDetailsDto>
                    {
                        Success = false,
                        Message = "Access denied: You can only cancel your own appointment."
                    });
                }
            }

            var result = await _appointmentService.UpdateAppointmentStatus(id, DefaultSettingsKeys.AppointmentCancelledStatusName);

            return HandleResult(result);
        }

        [HttpGet("unprocessed")]
        [Authorize(Roles = "Doctor, Admin")]
        public async Task<ActionResult<ApiResponse<UnprocessedAppointmentsDto>>> GetUnprocessedAppointments(int doctorId)
        {
            if (User.IsInRole("Doctor"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = await _context.Doctors.AnyAsync(doctor => doctor.Id == doctorId && doctor.UserId == currentIdentityUserId);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get unprocessed appointments for yourself."
                    });
                }
            }

            var result = await _appointmentService.GetUnprocessedAppointmentsIdsByDoctorIdAsync(doctorId);

            return HandleResult(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Doctor, Admin, Patient, Receptionist")]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> GetAppointmentById(int id)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == id
                    && appointment.Doctor.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own appointment."
                    });
                }
            }

            if (User.IsInRole("Patient"))
            {

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == id
                    && appointment.Patient.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own appointment."
                    });
                }
            }

            var result = await _appointmentService.GetByIdAsync(id);

            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Receptionist, Admin, Patient, Doctor")]
        public async Task<ActionResult<ApiResponse<PagedResult<AppointmentSummaryDto>>>> GetAll([FromQuery] AppointmentQueryParameters parameters)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Patient"))
            {

                bool isOwn = parameters.PatientId == await _context.Patients
                    .Where(patient => patient.UserId == currentIdentityUserId)
                    .Select(patient => patient.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own appointments."
                    });
                }
            }

            var result = await _appointmentService.GetAllPagedAsync(parameters);

            return HandleResult(result);
        }

        [HttpGet("Get-by-doctorId")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<List<AppointmentSummaryDto>>>> GetbyDoctorId(int doctorId, DateTime? date)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                var foundDoctorId = await _context.Doctors
                    .Where(d => d.UserId == currentIdentityUserId)
                    .Select(d => (int?)d.Id)
                    .FirstOrDefaultAsync();

                bool isOwn = foundDoctorId.HasValue && foundDoctorId.Value == doctorId;

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own appointments."
                    });
                }
            }

            var result = await _appointmentService.GetAppointmentsByDoctorIdAsync(doctorId, date);

            return HandleResult(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteAppointment(int id)
        {
            var result = await _appointmentService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Receptionist")]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> UpdateAppointment([FromBody] EditAppointmentDto editAppointmentDto)
        {
            var result = await _appointmentService.UpdateAsync(editAppointmentDto);

            return HandleResult(result);
        }

        [HttpGet("{id}/pdf")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<IActionResult> GetAppointmentPdf(int id)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {
                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == id
                    && appointment.Doctor.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, "Access denied: You can only generate Appointment Card PDF to your appointment.");
                }
            }

            var result = await _appointmentService.GeneratePdfAsync(id);

            if (!result.Success || result.Data == null)
            {
                return BadRequest(result.Message);
            }

            return File(result.Data, "application/pdf", $"Appointment_Card_{id}.pdf");
        }
    }
}
