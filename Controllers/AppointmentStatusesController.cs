namespace Imis.Controllers
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Imis.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentStatusesController : ImisController
    {
        protected readonly AppointmentStatusService _appointmentStatusService;

        public AppointmentStatusesController(AppointmentStatusService appointmentStatusService, MyDbContext context) : base(context)
        {
            _appointmentStatusService = appointmentStatusService;
        }

        [HttpGet("lookup")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetStatusesList()
        {
            var result = await _appointmentStatusService.GetLookupAsync();
            
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<AppointmentsStatusDto>>>> GetAllStatuses([FromQuery] PagedQueryParameters parameters)
        {
            var result = await _appointmentStatusService.GetAllPagedAsync(parameters);

            return HandleResult(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AppointmentsStatusDto>>> GetStatusById(int id)
        {
            var result = await _appointmentStatusService.GetByIdAsync(id);

            return HandleResult(result);
        }

        [HttpPost]
        [Authorize (Roles ="Admin")]
        public async Task<ActionResult<ApiResponse<AppointmentsStatusDto>>> CreateStatus([FromBody] NewAppointmentsStatusDto newStatusDto)
        {
            var result = await _appointmentStatusService.CreateAsync(newStatusDto);

            return HandleResult(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteStatus(int id)
        {
            var result = await _appointmentStatusService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<AppointmentsStatusDto>>> UpdateStatus(int id, [FromBody] EditAppointmentStatusDto statusDto)
        {
            var result = await _appointmentStatusService.UpdateAsync(statusDto);

            return HandleResult(result);
        }
    }
}
