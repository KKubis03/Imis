using Imis.Data.Models;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Microsoft.EntityFrameworkCore;

namespace Imis.Services
{
    public class TemplateService :
        BaseService<Template, TemplateDto, TemplateDto, NewTemplateDto, EditTemplateDto, TemplateQueryParameters, LookupDto>
    {
        public TemplateService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<ServiceResult<TemplateDto>> GetByIdAsync(int id)
        {
            try
            {
                var dto = await _context.Templates
                    .Where(template => template.Id == id && template.IsActive)
                    .Select(template => new TemplateDto
                    {
                        Id = template.Id,
                        Name = template.Name,
                        Code = template.Code,
                        Type = template.Type,
                        Description = template.Description,
                        HtmlContent = template.HtmlContent
                    })
                    .FirstOrDefaultAsync();

                if (dto == null)
                {
                    return ServiceResult<TemplateDto>
                        .Failure("Template not found.");
                }

                return ServiceResult<TemplateDto>
                    .Ok(dto, "Template retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<TemplateDto>
                    .Failure("An error occurred while retrieving the template.");
            }
        }

        public override async Task<ServiceResult<PagedResult<TemplateDto>>> GetAllPagedAsync(TemplateQueryParameters parameters)
        {
            try
            {
                var query = _context.Templates
                    .Where(template => template.IsActive);

                if (!string.IsNullOrWhiteSpace(parameters.Search))
                {
                    var search = parameters.Search.Trim();
                    query = query.Where(template =>
                        template.Name.Contains(search) ||
                        template.Description.Contains(search) ||
                        template.Code.Contains(search));
                }


                if (!string.IsNullOrWhiteSpace(parameters.SortBy))
                {
                    bool isDesc = parameters.SortOrder?.ToLower() == "desc";

                    query = parameters.SortBy.ToLower() switch
                    {
                        "name" => isDesc ? query.OrderByDescending(template => template.Name) :
                            query.OrderBy(template => template.Name),
                        "code" => isDesc ? query.OrderByDescending(template => template.Code) :
                            query.OrderBy(template => template.Code),
                        "description" => isDesc ? query.OrderByDescending(template => template.Description) :
                            query.OrderBy(template => template.Description),
                        _ => query.OrderBy(template => template.Id)
                    };
                }
                else
                {
                    query = query.OrderBy(template => template.CreationDateTime);
                }

                if (!string.IsNullOrWhiteSpace(parameters.Type))
                {
                    var type = parameters.Type.Trim();
                    query = query.Where(template => template.Type == type);
                }

                var totalCount = await query.CountAsync();

                var items = await query
                    .Skip((parameters.PageNr - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .Select(template => new TemplateDto
                    {
                        Id = template.Id,
                        Name = template.Name,
                        Code = template.Code,
                        Type = template.Type,
                        Description = template.Description,
                        HtmlContent = template.HtmlContent
                    })
                    .ToListAsync();

                var pagedResult = new PagedResult<TemplateDto>(items, totalCount, parameters.PageNr, parameters.PageSize);

                return ServiceResult<PagedResult<TemplateDto>>
                    .Ok(pagedResult, "Templates retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<PagedResult<TemplateDto>>
                    .Failure("An error occurred while retrieving the templates.");
            }
        }

        public override async Task<ServiceResult<TemplateDto>> CreateAsync(NewTemplateDto newTemplateDto)
        {
            try
            {
                var existingTemplate = await _context.Templates
                    .FirstOrDefaultAsync(template => template.Code == newTemplateDto.Code);

                if (existingTemplate != null)
                {
                    if (existingTemplate.IsActive)
                    {
                        return ServiceResult<TemplateDto>
                            .Failure($"A template with the code '{newTemplateDto.Code}' already exists in the system.");
                    }

                    existingTemplate.Name = newTemplateDto.Name;
                    existingTemplate.Type = newTemplateDto.Type;
                    existingTemplate.Description = newTemplateDto.Description;
                    existingTemplate.HtmlContent = newTemplateDto.HtmlContent;
                    existingTemplate.IsActive = true;
                    existingTemplate.EditDateTime = DateTime.UtcNow;
                    existingTemplate.DeleteDateTime = null;

                    await _context.SaveChangesAsync();

                    var existingDto = new TemplateDto
                    {
                        Id = existingTemplate.Id,
                        Name = existingTemplate.Name,
                        Code = existingTemplate.Code,
                        Type = newTemplateDto.Type,
                        Description = existingTemplate.Description,
                        HtmlContent = existingTemplate.HtmlContent,
                    };

                    return ServiceResult<TemplateDto>
                        .Ok(existingDto, $"The existing template with code '{newTemplateDto.Code}' was reactivated and updated successfully.");
                }

                var template = new Template
                {
                    Name = newTemplateDto.Name,
                    Code = newTemplateDto.Code,
                    Type = newTemplateDto.Type,
                    Description = newTemplateDto.Description,
                    HtmlContent = newTemplateDto.HtmlContent,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Templates.Add(template);
                await _context.SaveChangesAsync();

                var resultDto = new TemplateDto
                {
                    Id = template.Id,
                    Name = template.Name,
                    Code = template.Code,
                    Type = newTemplateDto.Type,
                    Description = template.Description,
                    HtmlContent = template.HtmlContent,
                };

                return ServiceResult<TemplateDto>
                    .Ok(resultDto, $"Template '{template.Name}' was created successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<TemplateDto>
                    .Failure($"Failed to save the template '{newTemplateDto.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult<TemplateDto>> UpdateAsync(EditTemplateDto editTemplateDto)
        {
            try
            {
                var template = await _context.Templates
                    .FirstOrDefaultAsync(template => template.Id == editTemplateDto.Id && template.IsActive);

                if (template == null)
                {
                    return ServiceResult<TemplateDto>
                        .Failure("Template not found.");
                }

                template.Name = editTemplateDto.Name;
                template.Description = editTemplateDto.Description;
                template.HtmlContent = editTemplateDto.HtmlContent;
                template.EditDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var resultDto = new TemplateDto
                {
                    Id = template.Id,
                    Name = template.Name,
                    Code = template.Code,
                    Description = template.Description,
                    HtmlContent = template.HtmlContent,
                };

                return ServiceResult<TemplateDto>
                    .Ok(resultDto, $"Template '{template.Name}' was updated successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<TemplateDto>
                    .Failure($"Failed to update the template '{editTemplateDto.Name}' due to a database error.");
            }
        }

        public override async Task<ServiceResult> DeleteAsync(int id)
        {
            try
            {
                var template = await _context.Templates
                        .FirstOrDefaultAsync(template => template.Id == id && template.IsActive);

                if (template == null)
                {
                    return ServiceResult
                        .Failure("Template not found.");
                }

                template.IsActive = false;
                template.DeleteDateTime = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return ServiceResult
                    .Ok($"Template '{template.Name}' was deleted successfully.");
            }
            catch (Exception)
            {
                return ServiceResult
                    .Failure($"Failed to delete the template due to a database error.");
            }
        }

        public async Task<ServiceResult<string>> GetHtmlContentByCodeAsync(string code)
        {
            try
            {
                var template = await _context.Templates
                    .FirstOrDefaultAsync(template => template.Code == code && template.IsActive);

                if (template == null)
                {
                    return ServiceResult<string>
                        .Failure($"Template with code '{code}' not found.");
                }

                var result = template.HtmlContent;

                return ServiceResult<string>
                    .Ok(result, $"HTML content for template with code '{code}' retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<string>
                    .Failure($"An error occurred while retrieving the template with code '{code}'.");
            }
        }

        public override async Task<ServiceResult<List<LookupDto>>> GetLookupAsync()
        {
            try
            {
                var lookupData = await _context.Templates
                    .Where(template => template.IsActive)
                    .Select(template => template.Type)
                    .Distinct()
                    .Select(type => new LookupDto { Id = type.Length, DisplayName = type })
                    .ToListAsync();

                return ServiceResult<List<LookupDto>>
                    .Ok(lookupData, "Template types retrieved successfully.");
            }
            catch (Exception)
            {
                return ServiceResult<List<LookupDto>>
                    .Failure("An error occurred while retrieving the template types.");
            }
        }
    }
}
