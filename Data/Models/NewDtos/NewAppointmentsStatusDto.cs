using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewAppointmentsStatusDto
    {
        [Required]
        [StringLength(100)]
        public string StatusName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
