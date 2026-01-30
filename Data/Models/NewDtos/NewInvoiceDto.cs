using System.ComponentModel.DataAnnotations;
using Imis.Data.Models.Dtos;

namespace Imis.Data.Models.NewDtos
{
    public class NewInvoiceDto
    {
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public int PaymentMethodId { get; set; }
        public string Currency { get; set; }
        public int? DiscountId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerTaxId { get; set; }
        public List<NewInvoiceItemDto> Items { get; set; } = new List<NewInvoiceItemDto>();
    }
}
