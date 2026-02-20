
namespace Imis.Data.Models.Dtos
{
    public class PatientDashboardDto
    {
        public List<AppointmentSummaryDto> PastAppoinments { get; set; } = new List<AppointmentSummaryDto>();
        public AppointmentSummaryDto UpcomingAppoinment { get; set; }
        public int TotalAppointments { get; set; }
        public int CancelledAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
        public string TotalSpent { get; set; }
    }
}
