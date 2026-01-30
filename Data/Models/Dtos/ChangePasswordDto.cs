using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.Dtos
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Old password is required")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "New password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Password are not equal")]
        [DataType(DataType.Password)]
        public string ConfirmNewPassword { get; set; }
    }
}
