namespace Imis.Services
{
    using Imis.Data.Models;
    using Imis.Data.Models.DTOs;
    using Imis.Data.Models.EditDtos;
    using Imis.Data.Models.NewDtos;
    using Imis.Data.Models.SelectDtos;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class PatientService : BaseService<Patient, PatientDto, NewPatientDto, EditPatientDto>
    {
        private readonly UserManager<IdentityUser> _userManager;
        public PatientService(MyDbContext dbContext, UserManager<IdentityUser> userManager) : base(dbContext)
        {
            _userManager = userManager;
        }

        public override async Task<PatientDto?> GetByIdAsync(int id)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            return patient == null ? null : ToDto(patient);
        }

        public override async Task<IEnumerable<PatientDto>> GetAllAsync(string searchInput)
        {
            var query = _context.Patients
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var search = searchInput.ToLower();

                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(search) ||
                    p.LastName.ToLower().Contains(search));
            }

            var patients = await query.ToListAsync();
            return patients.Select(ToDto);
        }

        public override async Task<PatientDto> CreateAsync(NewPatientDto dto)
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

                var identityResult = await _userManager.CreateAsync(user, "Patient123!");

                if (!identityResult.Succeeded)
                {
                    var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                    throw new Exception($"Błąd tworzenia konta Identity: {errors}");
                }

                await _userManager.AddToRoleAsync(user, "Patient");

                var patient = new Patient
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Pesel = dto.Pesel,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    CreationDateTime = DateTime.UtcNow,
                    IsActive = true,
                    UserId = user.Id
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(patient.Id);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public override async Task<PatientDto> UpdateAsync(EditPatientDto dto)
        {
            var patient = await _context.Patients.FindAsync(dto.Id);
            if (patient == null || !patient.IsActive)
            {
                throw new KeyNotFoundException($"Patient with id {dto.Id} not found.");
            }
            patient.FirstName = dto.FirstName;
            patient.LastName = dto.LastName;
            patient.DateOfBirth = dto.DateOfBirth;
            patient.Gender = dto.Gender;
            patient.Pesel = dto.Pesel;
            patient.PhoneNumber = dto.PhoneNumber;
            patient.Email = dto.Email;
            patient.EditDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ToDto(patient);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            var user = await _userManager.FindByIdAsync(patient.UserId);
            if (user == null) return false;
            var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (patient == null || !patient.IsActive)
            {
                return false;
            }
            patient.IsActive = false;
            patient.DeleteDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<SelectPatientDto>> GetPatientsList()
        {
            var patients = await _context.Patients
             .Where(d => d.IsActive)
             .Select(d => new SelectPatientDto
             {
                 Id = d.Id,
                 FullName = d.FirstName + " " + d.LastName,
                 Pesel = d.Pesel
             })
             .ToListAsync();
            return patients;
        }
        private PatientDto ToDto(Patient patient) =>
            new()
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Pesel = patient.Pesel,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber
            };
    }
}
