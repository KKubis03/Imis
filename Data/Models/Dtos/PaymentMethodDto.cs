namespace Imis.Data.Models.Dtos
{
    public class PaymentMethodDto
    {
        public int Id { get; set; }
        public string MethodName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
