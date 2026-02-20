using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.EditDtos
{
    public class EditTemplateDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public string HtmlContent { get; set; }
    }
}
