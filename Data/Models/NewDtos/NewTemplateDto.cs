using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewTemplateDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Type { get; set; }

        public string? Description { get; set; }

        [Required]
        public string HtmlContent { get; set; }
    }
}
