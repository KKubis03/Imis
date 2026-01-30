using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.Dtos
{
    public class AppointmentDetailsDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string? Notes { get; set; }
        public string? Diagnosis { get; set; }
        public string? Recommendations { get; set; }
    }
}
