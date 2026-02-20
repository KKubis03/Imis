namespace Imis.Data.Models.EditDtos
{
    public class EditInvoiceDto
    {
        public int Id { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public int PaymentMethodId { get; set; }
        public int DiscountId { get; set; }
    }
}
