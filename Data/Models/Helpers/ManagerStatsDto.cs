namespace Imis.Data.Models.Helpers
{
    public class ManagerStatsDto
    {
        // Appointment stats
        public int PlannedAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int CancelledAppointments { get; set; }
        public int TotalAppointments { get; set; }
        // Invoice stats
        public int IssuedInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalIncome { get; set; }
    }

}
