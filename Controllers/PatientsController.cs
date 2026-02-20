using Imis.Data.Models;
using Imis.Data.Models.DTOs;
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
    public class PatientsController : ImisController
    {
        protected readonly PatientService _patientService;

        private readonly UserManager<IdentityUser> _userManager;

        public PatientsController(PatientService patientService, MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _patientService = patientService;
            _userManager = userManager;
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Admin, Receptionist")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetPatientsList()
        {
            var patients = await _patientService.GetLookupAsync();

            return HandleResult(patients);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<ActionResult<ApiResponse<PagedResult<PatientDto>>>> GetAll([FromQuery] PatientQueryParameters parameters)
        {
            var patients = await _patientService.GetAllPagedAsync(parameters);

            return HandleResult(patients);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Receptionist, Patient, Doctor")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> GetPatient(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);

            return HandleResult(patient);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Patient")]
        public async Task<ActionResult<ApiResponse<PatientDto>>> UpdatePatient(int id, EditPatientDto patientDto)
        {
            var currentIdentityUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Patient"))
            {

                bool isOwn = patientDto.Id == await _context.Patients
                    .Where(patient => patient.UserId == currentIdentityUserId)
                    .Select(patient => patient.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only update your own data."
                    });
                }
            }

            var updatedPatient = await _patientService.UpdateAsync(patientDto);

            return HandleResult(updatedPatient);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PatientDto>>> CreatePatient(NewPatientDto newPatientDto)
        {
            var createdPatient = await _patientService.CreateAsync(newPatientDto);

            return HandleResult(createdPatient);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeletePatient(int id)
        {
            var result = await _patientService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
