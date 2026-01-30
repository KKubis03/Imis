using System.Globalization;

namespace Imis.Data.Models.Dtos
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentTypeId { get; set; }
        public int AppointmentStatusId { get; set; }
        public string AppointmentTypeName { get; set; }
        public string PatientName { get; set; }
        public string PatientSurname { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSurname { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentStatusName { get; set; }
        public int? InvoiceId {  get; set; }
        public bool HasDetails { get; set; }
    }
}
