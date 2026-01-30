using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : Controller
    {
        protected readonly DoctorScheduleService _doctorScheduleService;
        public ScheduleController(DoctorScheduleService doctorScheduleService)
        {
            _doctorScheduleService = doctorScheduleService;
        }
        [HttpGet("doctor-schedule")]
        public async Task<ActionResult> GetSchedulesByDoctorId(int id)
        {
            var schedules = await _doctorScheduleService.GetSchedulesByDoctorIdAsync(id);
            return Ok(schedules);
        }
        [HttpPost]
        public async Task<ActionResult> CreateSchedule([FromBody] NewDoctorScheduleDto newScheduleDto)
        {
            try
            {
                var createdSchedule = await _doctorScheduleService.CreateAsync(newScheduleDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetScheduleById(int id)
        {
            try
            {
                var schedule = await _doctorScheduleService.GetByIdAsync(id);
                return Ok(schedule);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetAllSchedules([FromQuery] string? search)
        {
            var schedules = await _doctorScheduleService.GetAllAsync(search);
            return Ok(schedules);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSchedule(int id)
        {
            var result = await _doctorScheduleService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Doctor schedule with id {id} not found");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateSchedule([FromBody] EditDoctorScheduleDto scheduleDto)
        {
            try
            {
                var updatedSchedule = await _doctorScheduleService.UpdateAsync(scheduleDto);
                return Ok(updatedSchedule);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("available-slots")]
        public async Task<ActionResult<List<string>>> GetAvailableSlots([FromQuery] int doctorId, [FromQuery] string date)
        {
            string format = "dd.MM.yyyy";

            if (!DateTime.TryParseExact(date, format, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                return BadRequest($"Nieprawidłowy format daty. Oczekiwany format to: {format}");
            }

            var result = await _doctorScheduleService.GetAvailableSlotsAsync(doctorId, parsedDate);
            return Ok(result);
        }
    }
}
