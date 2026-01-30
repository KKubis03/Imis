namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.SelectDtos;
    using Microsoft.EntityFrameworkCore;

    public class SpecializationService : BaseService<Specialization, SpecializationDto, NewSpecializationDto, EditSpecializationDto>
    {
        public SpecializationService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<SpecializationDto?> GetByIdAsync(int id)
        {
            var specialization = await _context.Specializations
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);
            return specialization == null ? null : ToDto(specialization);
        }

        public override async Task<IEnumerable<SpecializationDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.Specializations
                .Where(s => s.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(s =>
                    s.Name.ToLower().Contains(searchInput));
            }

            var specializations = await query.ToListAsync();
            return specializations.Select(ToDto);
        }

        public override async Task<SpecializationDto> CreateAsync(NewSpecializationDto dto)
        {
            var specialization = new Specialization
            {
                Name = dto.Name,
                Description = dto.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.Specializations.Add(specialization);
            await _context.SaveChangesAsync();
            return ToDto(specialization);
        }

        public override async Task<SpecializationDto> UpdateAsync(EditSpecializationDto dto)
        {
            var specialization = await _context.Specializations.FindAsync(dto.Id);
            if (specialization == null || !specialization.IsActive)
            {
                throw new KeyNotFoundException($"Specialization with id {dto.Id} not found.");
            }
            specialization.Name = dto.Name;
            specialization.Description = dto.Description;
            specialization.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(specialization);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var specialization = await _context.Specializations.FindAsync(id);
            if (specialization == null || !specialization.IsActive)
            {
                return false;
            }
            specialization.IsActive = false;
            specialization.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SelectDto>> GetSpecializationList()
        {
            var specializations = await _context.Specializations
             .Where(s => s.IsActive)
             .Select(s => new SelectDto
             {
                 Id = s.Id,
                 Name = s.Name
             })
             .ToListAsync();
            return specializations;
        }
        private static SpecializationDto ToDto(Specialization specialization) =>
            new()
            {
                Id = specialization.Id,
                Name = specialization.Name,
                Description = specialization.Description,
            };
    }
}
