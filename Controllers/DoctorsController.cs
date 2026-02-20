using Imis.Data.Models;
using Imis.Data.Models.Dtos;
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
    [Authorize]
    public class DoctorsController : ImisController
    {
        protected readonly DoctorService _doctorService;

        private readonly UserManager<IdentityUser> _userManager;

        public DoctorsController(DoctorService doctorService, MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _doctorService = doctorService;
            _userManager = userManager;
        }

        [HttpGet("lookup")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetDoctorsList()
        {
            var doctors = await _doctorService.GetLookupAsync();

            return HandleResult(doctors);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PagedResult<DoctorDto>>>> GetAllDoctors([FromQuery] DoctorQueryParameters parameters)
        {
            var doctors = await _doctorService.GetAllPagedAsync(parameters);

            return HandleResult(doctors);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Manager, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorDto>>> GetDoctorById(int id)
        {
            var doctor = await _doctorService.GetByIdAsync(id);

            return HandleResult(doctor);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<DoctorDto>>> CreateDoctor([FromBody] NewDoctorDto newDoctorDto)
        {
            var doctor = await _doctorService.CreateAsync(newDoctorDto);

            return HandleResult(doctor);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteDoctor(int id)
        {
            var result = await _doctorService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<DoctorDto>>> UpdateDoctor([FromBody] EditDoctorDto updatedDoctorDto)
        {
            if (User.IsInRole("Doctor"))
            {
                var currentIdentityUserId = _userManager.GetUserId(User);

                bool isOwn = updatedDoctorDto.Id == await _context.Doctors
                    .Where(doctor => doctor.UserId == currentIdentityUserId)
                    .Select(doctor => doctor.Id)
                    .FirstOrDefaultAsync();

                if (!isOwn)
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Access denied: You can only edit your own data."
                    });
                }
            }

            var doctor = await _doctorService.UpdateAsync(updatedDoctorDto);

            return HandleResult(doctor);
        }
    }
}
