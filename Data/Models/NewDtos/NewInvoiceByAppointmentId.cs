namespace Imis.Data.Models.NewDtos
{
    public class NewInvoiceByAppointmentId
    {
        public int AppointmentId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public int PaymentMethodId { get; set; }
        public string Currency { get; set; }
        public int? DiscountId { get; set; }
    }
}
