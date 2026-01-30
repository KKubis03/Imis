using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewUserDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

    }
}
