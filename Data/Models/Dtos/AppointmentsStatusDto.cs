namespace Imis.Data.Models.Dtos
{
    public class AppointmentsStatusDto
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
