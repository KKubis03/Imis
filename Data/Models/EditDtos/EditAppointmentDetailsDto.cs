namespace Imis.Data.Models.EditDtos
{
    public class EditAppointmentDetailsDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string? Notes { get; set; }
        public string? Diagnosis { get; set; }
        public string? Recommendations { get; set; }
    }
}
