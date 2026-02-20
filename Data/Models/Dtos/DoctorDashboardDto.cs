using Imis.Data.Models.Helpers;

namespace Imis.Data.Models.Dtos
{
    public class DoctorDashboardDto
    {
        public List<DoctorWeeklyStats> WeeklyStats { get; set; } = new List<DoctorWeeklyStats>();
        public List<DoctorMonthlyStats> MonthlyStats { get; set; } = new List<DoctorMonthlyStats>();
    }
}
