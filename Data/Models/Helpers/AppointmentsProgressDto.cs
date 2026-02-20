namespace Imis.Data.Models.Helpers
{
    public class AppointmentsProgressDto
    {
        public int Planned { get; set; }
        public int Completed { get; set; }
        public int Remaining { get; set; }
        public int Patients { get; set; }
    }
}
