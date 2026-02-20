using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.Helpers;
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
    public class DashboardsController : ImisController
    {
        protected readonly DoctorService _doctorService;

        protected readonly PatientService _patientService;

        protected readonly UserService _userService;

        protected readonly ManagerService _managerService;

        private readonly UserManager<IdentityUser> _userManager;

        public DashboardsController(DoctorService doctorService, PatientService patientService, ManagerService managerService, MyDbContext context, UserService userService, UserManager<IdentityUser> userManager) : base(context)
        {
            _doctorService = doctorService;
            _patientService = patientService;
            _managerService = managerService;
            _userService = userService;
            _userManager = userManager;
        }

        [HttpGet("doctor-stats")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorDashboardDto>>> GetDashboardStats(int doctorId)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = doctorId == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own dashboard data."
                    });
                }
            }

            var result = await _doctorService.GetDashboardStatsAsync(doctorId);

            return HandleResult(result);
        }

        [HttpGet("doctor-range-stats")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<AppointmentsProgressDto>>> GetAppointmentProgress(int doctorId, StatsRangeEnum range)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = doctorId == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own dashboard data."
                    });
                }
            }

            var result = await _doctorService.GetAppointmentsProgressAsync(doctorId, range);

            return HandleResult(result);
        }

        [HttpGet("patient")]
        [Authorize(Roles = "Admin, Patient")]
        public async Task<ActionResult<ApiResponse<PatientDashboardDto>>> GetDashboardData(int patientId)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Patient"))
            {

                bool isOwn = patientId == await _context.Patients
                    .Where(patient => patient.UserId == currentIdentityUserId)
                    .Select(patient => patient.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own dashboard data."
                    });
                }
            }

            var result = await _patientService.GetPatientDashboardDataAsync(patientId);

            return HandleResult(result);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> GetAdminDashboardData()
        {
            var result = await _userService.GetAdminDashboardDataAsync();

            return HandleResult(result);
        }

        [HttpGet("manager-stats")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<ManagerStatsDto>>> GetManagerStats(StatsRangeEnum range)
        {
            var result = await _managerService.GetManagerStatsAsync(range);

            return HandleResult(result);
        }

        [HttpGet("manager-income-chart")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<List<ChartDto>>>> GetManagerIncomeChart()
        {
            var result = await _managerService.GetIncomeStatsAsync();

            return HandleResult(result);
        }
    }
}
