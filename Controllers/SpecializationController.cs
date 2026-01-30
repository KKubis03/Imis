using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecializationController : Controller
    {
        protected readonly SpecializationService _specializationService;
        public SpecializationController(SpecializationService specializationService)
        {
            _specializationService = specializationService;
        }
        [HttpGet("select-list")]
        public async Task<ActionResult> GetSpecializationList()
        {
            var specializations = await _specializationService.GetSpecializationList();
            return Ok(specializations);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSpecializations([FromQuery] string? search)
        {
            var specializations = await _specializationService.GetAllAsync(search);
            return Ok(specializations);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpecializationById(int id)
        {
            try
            {
                var specialization = await _specializationService.GetByIdAsync(id);
                return Ok(specialization);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateSpecialization([FromBody] NewSpecializationDto dto)
        {
            var specialization = await _specializationService.CreateAsync(dto);
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpecialization(int id, [FromBody] EditSpecializationDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID mismatch");
            }
            try
            {
                var updatedSpecialization = await _specializationService.UpdateAsync(dto);
                return Ok(updatedSpecialization);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpecialization(int id)
        {
            var result = await _specializationService.DeleteAsync(id);
            if (!result)
            {
                return NotFound($"Specialization with id {id} not found.");
            }
            return NoContent();
        }
    }
}
