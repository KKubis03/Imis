namespace Imis.Data.Models
{
    public class InvoiceDetail
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        public string SellerName { get; set; }

        public string SellerAddress { get; set; }

        public string SellerTaxId { get; set; }

        public string SellerBankAccount { get; set; }

        public string SellerBankName { get; set; }

        public string BuyerName { get; set; }

        public string BuyerAddress { get; set; }

        public string BuyerTaxId { get; set; }

        public DateTime CreationDateTime { get; set; }

        public DateTime? EditDateTime { get; set; }

        public DateTime? DeleteDateTime { get; set; }

        public bool IsActive { get; set; }

        public virtual Invoice Invoice { get; set; } = null!;
    }
}
