namespace Imis.Controllers
{
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Services;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : Controller
    {
        protected readonly DepartmentService _departmentService;

        public DepartmentController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet("select-list")]
        public async Task<ActionResult> GetDepartmentsList()
        {
            var departments = await _departmentService.GetDepartmentsList();
            return Ok(departments);
        }
        [HttpGet]
        public async Task<ActionResult> GetAllDepartments([FromQuery] string? search)
        {
            var departments = await _departmentService.GetAllAsync(search);
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetDepartmentById(int id)
        {
            try
            {
                var department = await _departmentService.GetByIdAsync(id);
                return Ok(department);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateDepartment([FromBody] NewDepartmentDto newDepartmentDto)
        {
            try
            {
                var createdDepartment = await _departmentService.CreateAsync(newDepartmentDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result = await _departmentService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Department with id {id} not found");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDepartment([FromBody] EditDepartmentDto departmentDto)
        {
            try
            {
                await _departmentService.UpdateAsync(departmentDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
