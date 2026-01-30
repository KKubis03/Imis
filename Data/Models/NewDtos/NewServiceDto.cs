using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewServiceDto
    {
        [StringLength(150)]
        public string Name { get; set; } = null!;

        [StringLength(300)]
        public string? Description { get; set; }
        public int? DefaultDurationMinutes { get; set; }
    }
}
