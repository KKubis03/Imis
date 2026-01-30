using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.EditDtos
{
    public class EditSpecializationDto
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(300)]
        public string? Description { get; set; }
    }
}
