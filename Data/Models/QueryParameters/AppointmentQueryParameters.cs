namespace Imis.Data.Models.QueryParameters
{
    public class AppointmentQueryParameters : PagedQueryParameters
    {
        public int? StatusId { get; set; }
        public int? TypeId { get; set; }
        public DateOnly? Date { get; set; }
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
    }
}
