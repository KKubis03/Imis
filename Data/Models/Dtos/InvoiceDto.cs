using Imis.Data.Models.NewDtos;

namespace Imis.Data.Models.Dtos
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public int? AppointmentId { get; set; }
        public string StatusName { get; set; }
        public decimal DiscountPercentage { get; set; }
        public string DiscountName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public string PaymentMethodName { get; set; }
        public decimal TotalNet { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalGross { get; set; }
        public decimal TotalDiscountAmount { get; set; }
        public string Currency { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
        public InvoiceDetailDto? InvoiceDetails { get; set; } = new InvoiceDetailDto();
    }
}
