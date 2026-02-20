using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Imis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SpecializationsController : ImisController
    {
        protected readonly SpecializationService _specializationService;

        public SpecializationsController(SpecializationService specializationService, MyDbContext context) : base(context)
        {
            _specializationService = specializationService;
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Admin, Doctor")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetSpecializationList()
        {
            var specializations = await _specializationService.GetLookupAsync();

            return HandleResult(specializations);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<SpecializationDto>>>> GetAllSpecializations([FromQuery] PagedQueryParameters parameters)
        {
            var specializations = await _specializationService.GetAllPagedAsync(parameters);

            return HandleResult(specializations);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SpecializationDto>>> GetSpecializationById(int id)
        {
            var specialization = await _specializationService.GetByIdAsync(id);

            return HandleResult(specialization);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SpecializationDto>>> CreateSpecialization([FromBody] NewSpecializationDto dto)
        {
            var specialization = await _specializationService.CreateAsync(dto);

            return HandleResult(specialization);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SpecializationDto>>> UpdateSpecialization(int id, [FromBody] EditSpecializationDto dto)
        {
            var specialization = await _specializationService.UpdateAsync(dto);

            return HandleResult(specialization);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteSpecialization(int id)
        {
            var result = await _specializationService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
