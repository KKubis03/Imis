namespace Imis.Controllers
{
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Services;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentStatusController : Controller
    {
        protected readonly AppointmentStatusService _appointmentStatusService;

        public AppointmentStatusController(AppointmentStatusService appointmentStatusService)
        {
            _appointmentStatusService = appointmentStatusService;
        }

        [HttpGet("select-list")]
        public async Task<ActionResult> GetStatusesList()
        {
            var statuses = await _appointmentStatusService.GetStatusesList();
            return Ok(statuses);
        }
        [HttpGet]
        public async Task<ActionResult> GetAllStatuses([FromQuery] string? search)
        {
            var statuses = await _appointmentStatusService.GetAllAsync(search);
            return Ok(statuses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetStatusById(int id)
        {
            try
            {
                var status = await _appointmentStatusService.GetByIdAsync(id);
                return Ok(status);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateStatus([FromBody] NewAppointmentsStatusDto newStatusDto)
        {
            try
            {
                var createdStatus = await _appointmentStatusService.CreateAsync(newStatusDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStatus(int id)
        {
            var result = await _appointmentStatusService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] EditAppointmentStatusDto statusDto)
        {
            if (id != statusDto.Id)
            {
                return BadRequest("ID mismatch");
            }
            try
            {
                var updatedStatus = await _appointmentStatusService.UpdateAsync(statusDto);
                return Ok(updatedStatus);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
    }
