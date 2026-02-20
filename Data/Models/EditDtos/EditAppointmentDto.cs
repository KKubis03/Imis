namespace Imis.Data.Models.EditDtos
{
    public class EditAppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        //public int AppointmentStatusId { get; set; }
        public int AppointmentTypeId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
