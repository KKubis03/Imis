namespace Imis.Data.Models.Dtos
{
    public class PriceListDto
    {
        public int Id { get; set; }
        public int AppointmentTypeId { get; set; }
        public string AppointmentTypeName { get; set; }
        public decimal Price { get; set; }
    }
}
