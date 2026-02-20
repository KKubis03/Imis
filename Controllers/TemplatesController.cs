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
    
    public class TemplatesController : ImisController
    {
        protected readonly TemplateService _TemplateService;

        public TemplatesController(TemplateService templateService, MyDbContext context) : base(context)
        {
            _TemplateService = templateService;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<TemplateDto>>> GetTemplateById(int id)
        {
            var template = await _TemplateService.GetByIdAsync(id);

            return HandleResult(template);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<TemplateDto>>>> GetAllTemplates([FromQuery] TemplateQueryParameters parameters)
        {
            var templates = await _TemplateService.GetAllPagedAsync(parameters);

            return HandleResult(templates);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<TemplateDto>>> CreateTemplate([FromBody] NewTemplateDto newTemplateDto)
        {
            var template = await _TemplateService.CreateAsync(newTemplateDto);

            return HandleResult(template);
        }

        [HttpPatch]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<TemplateDto>>> UpdateTemplate([FromBody] EditTemplateDto editTemplateDto)
        {
            var template = await _TemplateService.UpdateAsync(editTemplateDto);

            return HandleResult(template);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteTemplate(int id)
        {
            var result = await _TemplateService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetTemplateTypesSelectList()
        {
            var templateTypes = await _TemplateService.GetLookupAsync();

            return HandleResult(templateTypes);
        }

        [HttpGet("content-by-code/{code}")]
        public async Task<ActionResult<ApiResponse<string>>> GetTemplateHrmlContentByCode(string code)
        {
            var templateContent = await _TemplateService.GetHtmlContentByCodeAsync(code);

            return HandleResult(templateContent);
        }
    }
}
