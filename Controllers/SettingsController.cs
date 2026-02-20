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
    

    public class SettingsController : ImisController
    {
        protected readonly SettingService settingService;

        public SettingsController(SettingService settingService, MyDbContext context) : base(context)
        {
            this.settingService = settingService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<SettingDto>>>> GetAllSettings([FromQuery] PagedQueryParameters parametes)
        {
            var settings = await settingService.GetAllPagedAsync(parametes);

            return HandleResult(settings);
        }

        [HttpGet("value/{key}")]
        public async Task<ActionResult<ApiResponse<string>>> GetByKey(string key)
        {
            var settings = await settingService.GetByKeyAsync(key);

            return HandleResult(settings);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SettingDto>>> GetSettingById(int id)
        {
            var setting = await settingService.GetByIdAsync(id);

            return HandleResult(setting);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SettingDto>>> CreateSetting([FromBody] NewSettingDto dto)
        {
            var setting = await settingService.CreateAsync(dto);

            return HandleResult(setting);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<SettingDto>>> UpdateSetting(int id, [FromBody] EditSettingDto dto)
        {
            var setting = await settingService.UpdateAsync(dto);

            return HandleResult(setting);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteSetting(int id)
        {
            var result = await settingService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
