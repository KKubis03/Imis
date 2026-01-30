namespace Imis.Data.Models.EditDtos
{
    public class EditDoctorDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? LicenseNumber { get; set; }
        public int SpecializationId { get; set; }
        public int DepartmentId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
