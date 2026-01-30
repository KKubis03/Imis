using System.ComponentModel.DataAnnotations;

namespace Imis.Data.Models.EditDtos
{
    public class EditSettingDto
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string SettingKey { get; set; } = null!;

        [StringLength(300)]
        public string? SettingValue { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }
    }
}
