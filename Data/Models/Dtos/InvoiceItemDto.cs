namespace Imis.Data.Models.Dtos
{
    public class InvoiceItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Unit { get; set; }
        public decimal VatRate { get; set; }
    }
}
