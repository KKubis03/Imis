using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewPatientsContactDto
    {
        [Required]
        public int PatientId { get; set; }
        [Required, StringLength(100)]
        public string ContactName { get; set; } = null!;
        [Required, StringLength(50)]
        public string Relation { get; set; } = null!;
        [StringLength(50)]
        public string? Phone { get; set; }
        [StringLength(150)]
        public string? Email { get; set; }
        public bool IsEmergencyContact { get; set; }
    }
}
