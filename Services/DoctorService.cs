namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.Dtos;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.SelectDtos;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class DoctorService : BaseService<Doctor, DoctorDto, NewDoctorDto, EditDoctorDto>
    {
        private readonly UserManager<IdentityUser> _userManager;
        public DoctorService(MyDbContext context, UserManager<IdentityUser> userManager) : base(context)
        {
            _userManager = userManager;
        }

        public override async Task<DoctorDto?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialization)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
            return doctor == null ? null : ToDto(doctor);
        }

        public override async Task<IEnumerable<DoctorDto>> GetAllAsync(string? searchInput)
        {
            var query = _context.Doctors
                .Include(d => d.Specialization)
                .Include(d => d.Department)
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(search) ||
                    p.LastName.ToLower().Contains(search));
            }

            var doctors = await query.ToListAsync();
            return doctors.Select(ToDto);
        }

        public override async Task<DoctorDto> CreateAsync(NewDoctorDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new IdentityUser
                {
                    UserName = dto.Email,
                    Email = dto.Email,
                    EmailConfirmed = true
                };

                var identityResult = await _userManager.CreateAsync(user, "Doctor123!");

                if (!identityResult.Succeeded)
                {
                    var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                    throw new Exception($"Błąd tworzenia konta Identity: {errors}");
                }

                await _userManager.AddToRoleAsync(user, "Doctor");

                var doctor = new Doctor
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    LicenseNumber = dto.LicenseNumber,
                    SpecializationId = dto.SpecializationId,
                    DepartmentId = dto.DepartmentId,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true,
                    UserId = user.Id
                };

                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(doctor.Id);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public override async Task<DoctorDto> UpdateAsync(EditDoctorDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(dto.Id);
            if (doctor == null || !doctor.IsActive)
            {
                throw new KeyNotFoundException($"Doctor with id {dto.Id} not found.");
            }
            doctor.FirstName = dto.FirstName;
            doctor.LastName = dto.LastName;
            doctor.LicenseNumber = dto.LicenseNumber;
            doctor.SpecializationId = dto.SpecializationId;
            doctor.DepartmentId = dto.DepartmentId;
            doctor.PhoneNumber = dto.PhoneNumber;
            doctor.Email = dto.Email;
            doctor.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return await GetByIdAsync(doctor.Id);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            var user = await _userManager.FindByIdAsync(doctor.UserId);
            if (user == null) return false;
            var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (doctor == null || !doctor.IsActive)
            {
                return false;
            }
            doctor.IsActive = false;
            doctor.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<SelectDoctorDto>> GetDoctorList()
        {
            var doctors = await _context.Doctors
             .Include(d => d.Department)
             .Where(d => d.IsActive)
             .Select(d => new SelectDoctorDto
             {
                 Id = d.Id,
                 FullName = d.FirstName + " " + d.LastName,
                 DepartmentName = d.Department.Name
             })
             .ToListAsync();
            return doctors;
        }
        private static DoctorDto ToDto(Doctor doctor) => 
            new()
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                LicenseNumber = doctor.LicenseNumber,
                SpecializationId = doctor.SpecializationId,
                DepartmentId = doctor.DepartmentId,
                SpecializationName = doctor.Specialization.Name,
                DepartmentName = doctor.Department.Name,
                PhoneNumber = doctor.PhoneNumber,
                Email = doctor.Email
            };
    }
}
