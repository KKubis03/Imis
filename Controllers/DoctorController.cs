using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : Controller
    {
        protected readonly DoctorService _doctorService;
        public DoctorController(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        [HttpGet("select-list")]
        public async Task<ActionResult> GetDoctorsList()
        {
            var doctors = await _doctorService.GetDoctorList();
            return Ok(doctors);
        }
        [HttpGet]
        public async Task<ActionResult> GetAllDoctors([FromQuery] string? search)
        {
            var doctors = await _doctorService.GetAllAsync(search);
            return Ok(doctors);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetDoctorById(int id)
        {
            try
            {
                var doctor = await _doctorService.GetByIdAsync(id);
                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateDoctor([FromBody] NewDoctorDto newDoctorDto)
        {
            try
            {
                var createdDoctor = await _doctorService.CreateAsync(newDoctorDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDoctor(int id)
        {
            var result = await _doctorService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDoctor(int id, [FromBody] EditDoctorDto updatedDoctorDto)
        {
            try
            {
                var updatedDoctor = await _doctorService.UpdateAsync(updatedDoctorDto);
                return Ok(updatedDoctor);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
