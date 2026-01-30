using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewPaymentDto
    {
        [Required]
        public int InvoiceId { get; set; }
        [Required]
        public int PaymentMethodId { get; set; }
        [Required]
        public DateTime PaymentDate { get; set; }
        [Required]
        public decimal Amount { get; set; }
    }
}
