using Imis.Data.Models.DTOs;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        protected readonly PatientService _patientService;

        public PatientsController(PatientService patientService)
        {
            _patientService = patientService;
        }
        [HttpGet("select-list")]
        public async Task<ActionResult> GetPatientsList()
        {
            var patients = await _patientService.GetPatientsList();
            return Ok(patients);
        }
        // GET: api/Patients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients([FromQuery] string? search)
        {
            var patientsDto = await _patientService.GetAllAsync(search);
            return Ok(patientsDto);
        }
        // GET: api/Patients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDto>> GetPatient(int id)
        {
            try
            {
                var patientDto = await _patientService.GetByIdAsync(id);
                return Ok(patientDto);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        // PUT: api/Patients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, EditPatientDto patientDto)
        {
            if (id != patientDto.Id)
            {
                return BadRequest("ID mismatch");
            }
            try
            {
                await _patientService.UpdateAsync(patientDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        // POST: api/Patients
        [HttpPost]
        public async Task<ActionResult<PatientDto>> CreatePatient(NewPatientDto newPatientDto)
        {
            var createdPatientDto = await _patientService.CreateAsync(newPatientDto);
            return Ok();
        }
        // DELETE: api/Patients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var result = await _patientService.DeleteAsync(id);
            if (!result)
            {
                return NotFound($"Patient with id {id} not found");
            }
            return NoContent();
        }
    }
}
