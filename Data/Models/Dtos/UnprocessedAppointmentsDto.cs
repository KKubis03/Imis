namespace Imis.Data.Models.Dtos
{
    public class UnprocessedAppointmentsDto
    {
        public int NumberOfUnprocessedAppointments { get; set; }
        public List<UnprocessedAppointmentDto>? UnprocessedAppointments { get; set; } = new List<UnprocessedAppointmentDto>();
    }
}
