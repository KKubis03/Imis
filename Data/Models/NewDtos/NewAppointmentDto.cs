using System.ComponentModel.DataAnnotations;
using Imis.Helpers;

namespace Imis.Data.Models.NewDtos
{
    public class NewAppointmentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int? PatientId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int? DoctorId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int? AppointmentTypeId { get; set; }

        [Required]
        [FutureDate]
        public DateTime? AppointmentDate { get; set; }
    }
}
