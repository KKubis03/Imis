using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewPatientsAddressDto
    {
        [Required]
        public int PatientId { get; set; }
        [Required, StringLength(200)]
        public string Street { get; set; } = null!;
        [Required, StringLength(100)]
        public string City { get; set; } = null!;
        [Required, StringLength(20)]
        public string PostalCode { get; set; } = null!;
        [Required, StringLength(100)]
        public string Country { get; set; } = null!;
    }
}
