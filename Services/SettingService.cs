namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Microsoft.EntityFrameworkCore;

    public class SettingService : BaseService<Setting, SettingDto, NewSettingDto, EditSettingDto>
    {
        public SettingService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<SettingDto?> GetByIdAsync(int id)
        {
            var setting = await _context.Settings
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return setting == null ? null : ToDto(setting);
        }

        public override async Task<IEnumerable<SettingDto>> GetAllAsync(string? searchInput)
        {
            var settings = await _context.Settings
                .Where(s => s.IsActive)
                .ToListAsync();
            return settings.Select(ToDto);
        }

        public override async Task<SettingDto> CreateAsync(NewSettingDto dto)
        {
            var setting = new Setting
            {
                SettingKey = dto.SettingKey,
                SettingValue = dto.SettingValue,
                Description = dto.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.Settings.Add(setting);
            await _context.SaveChangesAsync();
            return ToDto(setting);
        }

        public override async Task<SettingDto> UpdateAsync(EditSettingDto dto)
        {
            var setting = await _context.Settings.FindAsync(dto.Id);
            if (setting == null || !setting.IsActive)
            {
                throw new KeyNotFoundException($"Setting with id {dto.Id} not found.");
            }
            setting.SettingKey = dto.SettingKey;
            setting.SettingValue = dto.SettingValue;
            setting.Description = dto.Description;
            setting.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(setting);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var setting = await _context.Settings.FindAsync(id);
            if (setting == null || !setting.IsActive)
            {
                return false;
            }
            setting.IsActive = false;
            setting.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GetByKeyAsync(string key)
        {
            var setting = await _context.Settings
                .FirstOrDefaultAsync(s => s.SettingKey == key && s.IsActive);
            return setting.SettingValue ?? "";
        }

        private SettingDto ToDto(Setting setting) =>
            new()
            {
                Id = setting.Id,
                SettingKey = setting.SettingKey,
                SettingValue = setting.SettingValue,
                Description = setting.Description
            };
    }
}
