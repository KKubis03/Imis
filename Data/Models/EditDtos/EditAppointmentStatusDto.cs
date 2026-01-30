namespace Imis.Data.Models.EditDtos
{
    public class EditAppointmentStatusDto
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
