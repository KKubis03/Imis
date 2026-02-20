using Imis.Data.Models;
using Imis.Data.Models.Dtos;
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
    public class AppointmentTypesController : ImisController
    {
        protected readonly AppoinmentTypeService _appointmentTypeService;

        public AppointmentTypesController(AppoinmentTypeService appointmentTypeService, MyDbContext context) : base(context)
        {
            _appointmentTypeService = appointmentTypeService;
        }

        [HttpGet("lookup")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetAppointmentTypesList()
        {
            var result = await _appointmentTypeService.GetLookupAsync();

            return HandleResult(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AppointmentTypeDto>>> CreateAppointmentType([FromBody] NewAppointmentTypeDto newAppointmentTypeDto)
        {
            var result = await _appointmentTypeService.CreateAsync(newAppointmentTypeDto);

            return HandleResult(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AppointmentTypeDto>>> GetAppointmentTypeById(int id)
        {
            var result = await _appointmentTypeService.GetByIdAsync(id);

            return HandleResult(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<AppointmentTypeDto>>>> GetAllAppointmentTypes([FromQuery] PagedQueryParameters parameters)
        {
            var result = await _appointmentTypeService.GetAllPagedAsync(parameters);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AppointmentTypeDto>>> UpdateAppointmentType([FromBody] AppointmentTypeDto appointmentTypeDto)
        {
            var result = await _appointmentTypeService.UpdateAsync(appointmentTypeDto);

            return HandleResult(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteAppointmentType(int id)
        {
            var result = await _appointmentTypeService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
