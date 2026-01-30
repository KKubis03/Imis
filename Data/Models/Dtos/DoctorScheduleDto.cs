namespace Imis.Data.Models.Dtos
{
    public class DoctorScheduleDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSurname { get; set; }
        public int DayOfTheWeek { get; set; }
        public string DayOfTheWeekLabel { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public TimeOnly SlotDuration { get; set; }
    }
}
