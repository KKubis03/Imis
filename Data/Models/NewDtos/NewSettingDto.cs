using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.NewDtos
{
    public class NewSettingDto
    {
        [StringLength(100)]
        public string SettingKey { get; set; } = null!;

        [StringLength(300)]
        public string? SettingValue { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }
    }
}
