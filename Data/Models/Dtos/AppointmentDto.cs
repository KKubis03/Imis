using Imis.Data.Models.DTOs;

namespace Imis.Data.Models.Dtos
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int AppointmentTypeId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTypeName { get; set; }
        public string AppointmentStatusName { get; set; }
        public decimal UnitPrice { get; set; }
        public int? InvoiceId {  get; set; }
        public PatientDto Patient { get; set; } = new PatientDto();
        public DoctorDto Doctor { get; set; } = new DoctorDto();
        public AppointmentDetailsDto? Details { get; set; } = new AppointmentDetailsDto();
    }
}
