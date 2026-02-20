namespace Imis.Data.Models.QueryParameters
{
    public class InvoiceQueryParameters : PagedQueryParameters
    {
        public int? StatusId { get; set; }
        public decimal? TotalGrossMin { get; set; }
        public decimal? TotalGrossMax { get; set; }
        public DateOnly? IssueDate { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}
