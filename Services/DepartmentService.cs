namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.SelectDtos;
    using Microsoft.EntityFrameworkCore;

    public class DepartmentService : BaseService<Department, DepartmentDto, NewDepartmentDto, EditDepartmentDto>
    {
        public DepartmentService(MyDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
            return department == null ? null : ToDto(department);
        }

        public override async Task<IEnumerable<DepartmentDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.Departments
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(d =>
                    d.Name.ToLower().Contains(searchInput));
            }

            var departments = await query.ToListAsync();
            return departments.Select(ToDto);
        }

        public override async Task<DepartmentDto> CreateAsync(NewDepartmentDto newDepartment)
        {
            var department = new Department
            {
                Name = newDepartment.Name,
                Description = newDepartment.Description,
                CreationDateTime = DateTime.UtcNow,
                IsActive = true
            };
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return ToDto(department);
        }

        public override async Task<DepartmentDto> UpdateAsync(EditDepartmentDto departmentDto)
        {
            var department = await _context.Departments.FindAsync(departmentDto.Id);
            if (department == null || !department.IsActive)
            {
                throw new KeyNotFoundException("Department not found");
            }
            department.Name = departmentDto.Name;
            department.Description = departmentDto.Description;
            department.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(department);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null || !department.IsActive)
            {
                return false;
            }
            department.IsActive = false;
            department.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<SelectDto>> GetDepartmentsList()
        {
            var dep = await _context.Departments
             .Where(d => d.IsActive)
             .Select(d => new SelectDto
             {
                 Id = d.Id,
                 Name = d.Name,
             })
             .ToListAsync();
            return dep;
        }

        private static DepartmentDto ToDto(Department department)
        {
            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description
            };
        }
    }
}
