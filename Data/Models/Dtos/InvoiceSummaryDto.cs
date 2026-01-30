namespace Imis.Data.Models.Dtos
{
    public class InvoiceSummaryDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public string StatusName { get; set; }
        public decimal TotalGross { get; set; }
        public string Currency { get; set; }
    }
}
