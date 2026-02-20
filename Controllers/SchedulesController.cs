using Imis.Data.Models;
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
    public class SchedulesController : ImisController
    {
        protected readonly DoctorScheduleService _doctorScheduleService;

        private readonly UserManager<IdentityUser> _userManager;

        public SchedulesController(DoctorScheduleService doctorScheduleService, MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _doctorScheduleService = doctorScheduleService;
            _userManager = userManager;
        }

        [HttpGet("doctor-schedule")]
        [Authorize(Roles = "Admin, Manager, Doctor")]
        public async Task<ActionResult<ApiResponse<List<DoctorScheduleDto>>>> GetSchedulesByDoctorId(int id)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = id == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own schedule."
                    });
                }
            }

            var schedules = await _doctorScheduleService.GetSchedulesByDoctorIdAsync(id);

            return HandleResult(schedules);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorScheduleDto>>> CreateSchedule([FromBody] NewDoctorScheduleDto newScheduleDto)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = newScheduleDto.DoctorId == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own schedule."
                    });
                }
            }

            var schedule = await _doctorScheduleService.CreateAsync(newScheduleDto);

            return HandleResult(schedule);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorScheduleDto>>> GetScheduleById(int id)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = id == await _context.DoctorSchedules
                    .Where(schedule => schedule.Id == id)
                    .Join(_context.Doctors, schedule => schedule.DoctorId, doctor => doctor.Id, (schedule, doctor) => new { schedule, doctor })
                    .Where(joined => joined.doctor.UserId == currentIdentityUserId)
                    .Select(joined => joined.schedule.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own schedule."
                    });
                }
            }

            var schedule = await _doctorScheduleService.GetByIdAsync(id);

            return HandleResult(schedule);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<DoctorScheduleDto>>>> GetAllSchedules([FromQuery] PagedQueryParameters parameters)
        {
            var schedules = await _doctorScheduleService.GetAllPagedAsync(parameters);

            return HandleResult(schedules);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteSchedule(int id)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = id == await _context.DoctorSchedules
                    .Where(schedule => schedule.Id == id)
                    .Join(_context.Doctors, schedule => schedule.DoctorId, doctor => doctor.Id, (schedule, doctor) => new { schedule, doctor })
                    .Where(joined => joined.doctor.UserId == currentIdentityUserId)
                    .Select(joined => joined.schedule.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only delete your own schedule."
                    });
                }
            }

            var result = await _doctorScheduleService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorScheduleDto>>> UpdateSchedule([FromBody] EditDoctorScheduleDto editScheduleDto)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Doctor"))
            {

                bool isOwn = editScheduleDto.DoctorId == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only get your own schedule."
                    });
                }
            }

            var schedule = await _doctorScheduleService.UpdateAsync(editScheduleDto);

            return HandleResult(schedule);
        }

        [HttpGet("available-slots")]
        public async Task<ActionResult<ApiResponse<List<string>>>> GetAvailableSlots([FromQuery] int doctorId, [FromQuery] string date)
        {
            string format = "dd.MM.yyyy";

            if (!DateTime.TryParseExact(date, format, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                return BadRequest($"Bad date format. Expected: {format}");
            }

            var result = await _doctorScheduleService.GetAvailableSlotsAsync(doctorId, parsedDate);

            return HandleResult(result);
        }
    }
}
