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
    public class DepartmentsController : ImisController
    {
        protected readonly DepartmentService _departmentService;

        public DepartmentsController(DepartmentService departmentService, MyDbContext context) : base(context)
        {
            _departmentService = departmentService;
        }

        [Authorize]
        [HttpGet("lookup")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetDepartmentsList()
        {
            var departments = await _departmentService.GetLookupAsync();

            return HandleResult(departments);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<ApiResponse<PagedResult<DepartmentDto>>>> GetAllDepartments([FromQuery] PagedQueryParameters parameters)
        {
            var departments = await _departmentService.GetAllPagedAsync(parameters);

            return HandleResult(departments);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetDepartmentById(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);

            return HandleResult(department);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> CreateDepartment([FromBody] NewDepartmentDto newDepartmentDto)
        {
            var department = await _departmentService.CreateAsync(newDepartmentDto);

            return HandleResult(department);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteDepartment(int id)
        {
            var result = await _departmentService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> UpdateDepartment([FromBody] EditDepartmentDto departmentDto)
        {
            var updatedDepartment = await _departmentService.UpdateAsync(departmentDto);

            return HandleResult(updatedDepartment);
        }

        [HttpGet("all-with-doctors")]
        public async Task<ActionResult<ApiResponse<List<DepartmentWithDoctorsDto>>>> GetAllDepartmentsWithDoctors()
        {
            var departments = await _departmentService.GetAllWithDoctorsAsync();

            return HandleResult(departments);
        }
    }
}
