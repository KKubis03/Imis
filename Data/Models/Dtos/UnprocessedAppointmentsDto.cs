namespace Imis.Data.Models.Dtos
{
    public class UnprocessedAppointmentsDto
    {
        public int NumberOfUnprocessedAppointments { get; set; }
        public List<AppointmentDto>? UnprocessedAppointments { get; set; } = new List<AppointmentDto>();
    }
}
