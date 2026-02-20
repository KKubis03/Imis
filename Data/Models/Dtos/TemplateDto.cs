namespace Imis.Data.Models.Dtos
{
    public class TemplateDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string Type { get; set; }

        public string? Description { get; set; }

        public string HtmlContent { get; set; }
    }
}
