namespace Imis.Data.Models.NewDtos
{
    using System.ComponentModel.DataAnnotations;

    public class NewDoctorDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = null!;

        [StringLength(50)]
        public string? LicenseNumber { get; set; }

        [Required]
        public int SpecializationId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [StringLength(50)]
        public string? PhoneNumber { get; set; }

        [StringLength(150)]
        public string? Email { get; set; }
    }
}
