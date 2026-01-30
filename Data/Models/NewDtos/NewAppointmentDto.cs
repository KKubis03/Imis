using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewAppointmentDto
    {
        [Required]
        public int PatientId { get; set; }
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public int AppointmentTypeId { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}
