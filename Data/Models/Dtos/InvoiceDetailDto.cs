namespace Imis.Data.Models.Dtos
{
    public class InvoiceDetailDto
    {
        public int Id { get; set; }
        public string SellerName { get; set; }
        public string SellerAddress { get; set; }
        public string SellerTaxId { get; set; }
        public string SellerBankAccount { get; set; }
        public string SellerBankName { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerTaxId { get; set; }
    }
}
