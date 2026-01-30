using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentDetailsController : Controller
    {
        protected readonly AppointmentDetailsService _appointmentDetailsService;
        protected readonly AppointmentService _appointmentService;
        public AppointmentDetailsController(AppointmentDetailsService appointmentDetailsService, AppointmentService appointmentService)
        {
            _appointmentDetailsService = appointmentDetailsService;
            _appointmentService = appointmentService;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetAppointmentDetailsById(int id)
        {
            try
            {
                var appointment = await _appointmentDetailsService.GetByIdAsync(id);
                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetAllAppointments([FromQuery] string? search)
        {
            var appointments = await _appointmentDetailsService.GetAllAsync(search);
            return Ok(appointments);
        }
        [HttpPost]
        public async Task<ActionResult> CreateAppointment([FromBody] NewAppointmentDetailsDto newAppointmentDetailsDto)
        {
            try
            {
                await _appointmentDetailsService.CreateAsync(newAppointmentDetailsDto);
                await _appointmentService.UpdateAppointmentStatus(newAppointmentDetailsDto.AppointmentId, 8);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAppointment(int id, [FromBody] EditAppointmentDetailsDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID mismatch");
            }
            try
            {
                var updatedAppointment = await _appointmentDetailsService.UpdateAsync(dto);
                await _appointmentService.UpdateAppointmentStatus(dto.AppointmentId, 8);
                return Ok(updatedAppointment);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAppointment(int id)
        {
            var result = await _appointmentDetailsService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Appointment with id {id} not found");
        }
        [HttpGet("by-appointment/{appointmentId}")]
        public async Task<ActionResult> GetDetailsByAppointmentId(int appointmentId)
        {
            try
            {
                var details = await _appointmentDetailsService.GetByAppointmentIdAsync(appointmentId);
                return Ok(details);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
