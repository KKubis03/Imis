using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewDepartmentDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(300)]
        public string? Description { get; set; }
    }
}
