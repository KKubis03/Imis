using System.ComponentModel;

namespace Imis.Data.Models.NewDtos
{
    public class NewDoctorScheduleDto
    {
        public int DoctorId { get; set; }
        public DayOfWeek DayOfTheWeek { get; set; }
        [DefaultValue("08:00:00")]
        public TimeOnly StartTime { get; set; }
        [DefaultValue("16:00:00")]
        public TimeOnly EndTime { get; set; }
        [DefaultValue("00:30:00")]
        public TimeOnly SlotDuration { get; set; }
    }
}
