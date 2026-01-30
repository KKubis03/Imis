namespace Imis.Data.Models.Dtos
{
    public class InvoiceStatusDto
    {
        public int Id { get; set; }
        public string StatusName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
