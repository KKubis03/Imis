using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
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
    public class AppointmentDetailsController : ImisController
    {
        protected readonly AppointmentDetailsService _appointmentDetailsService;

        protected readonly AppointmentService _appointmentService;

        private readonly UserManager<IdentityUser> _userManager;


        public AppointmentDetailsController(AppointmentDetailsService appointmentDetailsService, AppointmentService appointmentService, MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _appointmentDetailsService = appointmentDetailsService;
            _appointmentService = appointmentService;
            _userManager = userManager;
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<AppointmentDetailsDto>>> CreateAppointmentDetails([FromBody] NewAppointmentDetailsDto newAppointmentDetailsDto)
        {
            if (User.IsInRole("Doctor"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == newAppointmentDetailsDto.AppointmentId
                    && appointment.Doctor.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<AppointmentDetailsDto>
                    {
                        Success = false,
                        Message = "Access denied: You can only add details to your own appointments."
                    });
                }
            }

            var result = await _appointmentDetailsService.CreateAsync(newAppointmentDetailsDto);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<AppointmentDetailsDto>>> UpdateAppointmentDetails(int id, [FromBody] EditAppointmentDetailsDto editAppointmentDetailsDto)
        {
            if (User.IsInRole("Doctor"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = await _context.Appointments
                    .AnyAsync(appointment => appointment.Id == editAppointmentDetailsDto.AppointmentId
                    && appointment.Doctor.UserId == currentIdentityUserId
                    && appointment.IsActive);

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<AppointmentDetailsDto>
                    {
                        Success = false,
                        Message = "Access denied: You can only update details to your own appointments."
                    });
                }
            }

            var result = await _appointmentDetailsService.UpdateAsync(editAppointmentDetailsDto);

            return HandleResult(result);
        }
    }
}
