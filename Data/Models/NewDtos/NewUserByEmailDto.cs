using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewUserByEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
