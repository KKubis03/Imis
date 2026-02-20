namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.Helpers;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.QueryParameters;
    using Microsoft.EntityFrameworkCore;

    public class SettingService :
        BaseService<Setting, SettingDto, SettingDto, NewSettingDto, EditSettingDto, PagedQueryParameters, LookupDto>
    {
        public SettingService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<SettingDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Settings
                    .Where(setting => setting.Id == id && setting.IsActive)
                    .Select(setting => new SettingDto
                    {
                        Id = setting.Id,
                        SettingKey = setting.SettingKey,
                        SettingValue = setting.SettingValue,
                        Description = setting.Description
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<SettingDto>
                        .Failure("Setting not found.");
                }

                return ServiceResult<SettingDto>
                    .Ok(dto, "Setting retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SettingDto>
                    .Failure("An error occurred while retrieving the setting.");
            }
        }

        public override async Task<ServiceResult<PagedResult<SettingDto>>> GetAllPagedAsync(PagedQueryParameters parameters)
        {
            try
            {
                var query = _context.Settings
                    .Where(setting => setting.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(setting =>
                        setting.SettingKey.Contains(search) ||
                        setting.Description.Contains(search));
                }

                var totalCount = await query.CountAsync();

                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "settingkey" => isDesc ? query.OrderByDescending(setting => setting.SettingKey) :
                            query.OrderBy(setting => setting.SettingKey),
                        "settingvalue" => isDesc ? query.OrderByDescending(setting => setting.SettingValue) :
                            query.OrderBy(setting => setting.SettingValue),
                        "description" => isDesc ? query.OrderByDescending(setting => setting.Description) :
                            query.OrderBy(setting => setting.Description),
                        _ => query.OrderBy(setting => setting.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(setting => setting.CreationDateTime);
                }

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(setting => new SettingDto
                    {
                        Id = setting.Id,
                        SettingKey = setting.SettingKey,
                        SettingValue = setting.SettingValue,
                        Description = setting.Description
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<SettingDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<SettingDto>>
                    .Ok(pagedResult, "Settings retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<SettingDto>>
                    .Failure("An error occurred while retrieving settings.");
            }
        }

        public override async Task<ServiceResult<SettingDto>> CreateAsync(NewSettingDto newSettingDto)
        {
            try
            {
                var existingSetting = await _context.Settings
                    .FirstOrDefaultAsync(setting => setting.SettingKey.ToLower() == newSettingDto.SettingKey.ToLower());

                if (existingSetting != null)
                {
                    existingSetting.SettingValue = newSettingDto.SettingValue;
                    existingSetting.Description = newSettingDto.Description;
                    existingSetting.IsActive = true;

                    await _context.SaveChangesAsync();

                    var existingDto = new SettingDto
                    {
                        Id = existingSetting.Id,
                        SettingKey = existingSetting.SettingKey,
                        SettingValue = existingSetting.SettingValue,
                        Description = existingSetting.Description
                    };

                    return ServiceResult<SettingDto>
                        .Ok(existingDto, "Existing setting updated successfully.");
                }

                var setting = new Setting
                {
                    SettingKey = newSettingDto.SettingKey,
                    SettingValue = newSettingDto.SettingValue,
                    Description = newSettingDto.Description,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Settings.Add(setting);
                await _context.SaveChangesAsync();

                var dto = new SettingDto
                {
                    Id = setting.Id,
                    SettingKey = setting.SettingKey,
                    SettingValue = setting.SettingValue,
                    Description = setting.Description
                };

                return ServiceResult<SettingDto>
                    .Ok(dto, "Setting created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SettingDto>
                    .Failure("An error occurred while creating the setting.");
            }
        }

        public override async Task<ServiceResult<SettingDto>> UpdateAsync(EditSettingDto editSettingDto)
        {
            try
            {
                var existingSetting = await _context.Settings
                    .FirstOrDefaultAsync(setting => setting.SettingKey.ToLower() == editSettingDto.SettingKey.ToLower()
                    && setting.Id != editSettingDto.Id);

                if (existingSetting != null)
                {
                    return ServiceResult<SettingDto>
                        .Failure("A setting with the same key already exists.");
                }
                var setting = await _context.Settings
                    .FirstOrDefaultAsync(setting => setting.Id == editSettingDto.Id && setting.IsActive);

                if (setting == null)
                {
                    return ServiceResult<SettingDto>
                        .Failure("Setting not found.");
                }

                setting.SettingKey = editSettingDto.SettingKey;
                setting.SettingValue = editSettingDto.SettingValue;
                setting.Description = editSettingDto.Description;
                setting.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new SettingDto
                {
                    Id = setting.Id,
                    SettingKey = setting.SettingKey,
                    SettingValue = setting.SettingValue,
                    Description = setting.Description
                };

                return ServiceResult<SettingDto>
                    .Ok(resultDto, "Setting updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<SettingDto>
                    .Failure("An error occurred while validating the setting key.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var setting = await _context.Settings
                        .FirstOrDefaultAsync(setting => setting.Id == id && setting.IsActive);

                if (setting == null)
                {
                    return ServiceResult
                        .Failure("Setting not found.");
                }

                setting.IsActive = false;
                setting.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok("Setting deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure("An error occurred while deleting the setting.");
            }
        }

        public async Task<ServiceResult<string>> GetByKeyAsync(string key)
        {
            try
            {
                var result = await _context.Settings
                    .Where(setting => setting.SettingKey == key && setting.IsActive)
                    .Select(setting => setting.SettingValue ?? "")
                    .FirstOrDefaultAsync() ?? null;

                if (result == null)
                {
                    return ServiceResult<string>
                        .Failure("Setting not found.");
                }

                return ServiceResult<string>
                    .Ok(result, "Setting value retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<string>
                    .Failure("An error occurred while retrieving the setting value.");
            }
        }
    }
}
