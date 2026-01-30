namespace Imis.Data.Models.EditDtos
{
    public class EditInvoiceItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
