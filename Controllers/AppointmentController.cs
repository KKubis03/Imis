using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : Controller
    {
        protected readonly AppointmentService _appointmentService;
        public AppointmentController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpPost]
        public async Task<ActionResult> CreateAppointment([FromBody] NewAppointmentDto newAppointmentDto)
        {
            try
            {
                var createdAppointment = await _appointmentService.CreateAsync(newAppointmentDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("complete")]
        public async Task<ActionResult> CompleteAppointment(int appointmentId)
        {
            try
            {
                await _appointmentService.UpdateAppointmentStatus(appointmentId, 9);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("cancel")]
        public async Task<ActionResult> CancelAppointment(int appointmentId)
        {
            try
            {
                await _appointmentService.UpdateAppointmentStatus(appointmentId, 10);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update unprocessed appointments that are past their appointment date
        [HttpPost("unprocessed")]
        public async Task<ActionResult> UpdateUnprocessedAppointments()
        {
            try
            {
                await _appointmentService.UpdateExpiredAppointmentsStatusAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Get unprocessed appointments by doctorId
        [HttpGet("unprocessed")]
        public async Task<ActionResult> GetUnprocessedAppointments(int doctorId)
        {
            try
            {
                var appointments = await _appointmentService.GetUnprocessedAppointmentsByDoctorIdAsync(doctorId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetAppointmentById(int id)
        {
            try
            {
                var appointment = await _appointmentService.GetByIdAsync(id);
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
            var appointments = await _appointmentService.GetAllAsync(search);
            return Ok(appointments);
        }
        [HttpGet("Get-by-doctorId")]
        public async Task<ActionResult> GetbyDoctorId(int id, DateTime? date)
        {
            var appointments = await _appointmentService.GetAppointmentsByDoctorIdAsync(id, date);
            return Ok(appointments);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAppointment(int id)
        {
            var result = await _appointmentService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Appointment with id {id} not found");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAppointment([FromBody] EditAppointmentDto appointmentDto)
        {
            try
            {
                await _appointmentService.UpdateAsync(appointmentDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
