using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : Controller
    {
        protected readonly SettingService settingService;
        public SettingsController(SettingService settingService)
        {
            this.settingService = settingService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSettings([FromQuery] string? search)
        {
            var settings = await settingService.GetAllAsync(search);
            return Ok(settings);
        }
        [HttpGet("get-value")]
        public async Task<IActionResult> GetByKey(string key)
        {
            var settings = await settingService.GetByKeyAsync(key);
            return Ok(settings);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSettingById(int id)
        {
            try
            {
                var setting = await settingService.GetByIdAsync(id);
                return Ok(setting);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateSetting([FromBody] NewSettingDto dto)
        {
            var setting = await settingService.CreateAsync(dto);
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSetting(int id, [FromBody] EditSettingDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID mismatch");
            }
            try
            {
                var updatedSetting = await settingService.UpdateAsync(dto);
                return Ok(updatedSetting);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSetting(int id)
        {
            var result = await settingService.DeleteAsync(id);
            if (!result)
            {
                return NotFound($"Setting with id {id} not found or already inactive.");
            }
            return NoContent();
        }
    }
}
