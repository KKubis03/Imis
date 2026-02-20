namespace Imis.Data.Models.Dtos
{
    public class AppointmentSummaryDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string AppointmentTypeName { get; set; }
        public string PatientFullName { get; set; }
        public string DoctorFullName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentStatusName { get; set; }
        public int? InvoiceId { get; set; }
    }
}
