using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentTypeController : Controller
    {
        protected readonly AppoinmentTypeService _appointmentTypeService;
        public AppointmentTypeController(AppoinmentTypeService appointmentTypeService)
        {
            _appointmentTypeService = appointmentTypeService;
        }
        [HttpPost]
        public async Task<ActionResult> CreateAppointmentType([FromBody] NewAppointmentTypeDto newAppointmentTypeDto)
        {
            try
            {
                var createdAppointmentType = await _appointmentTypeService.CreateAsync(newAppointmentTypeDto);
                return Ok(createdAppointmentType);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetAppointmentTypeById(int id)
        {
            try
            {
                var appointmentType = await _appointmentTypeService.GetByIdAsync(id);
                if (appointmentType == null)
                {
                    return NotFound();
                }
                return Ok(appointmentType);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetAllAppointmentTypes([FromQuery] string? searchInput)
        {
            try
            {
                var appointmentTypes = await _appointmentTypeService.GetAllAsync(searchInput);
                return Ok(appointmentTypes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAppointmentType([FromBody] AppointmentTypeDto appointmentTypeDto)
        {
            try
            {
                var updatedAppointmentType = await _appointmentTypeService.UpdateAsync(appointmentTypeDto);
                return Ok(updatedAppointmentType);
            }
            catch (KeyNotFoundException knfEx)
            {
                return NotFound(knfEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAppointmentType(int id)
        {
            try
            {
                var result = await _appointmentTypeService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
