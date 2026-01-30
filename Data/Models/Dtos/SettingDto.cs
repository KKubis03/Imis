namespace Imis.Data.Models.Dtos
{
    public class SettingDto
    {
        public int Id { get; set; }
        public string SettingKey { get; set; } = null!;
        public string? SettingValue { get; set; }
        public string? Description { get; set; }
    }
}
