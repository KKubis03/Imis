namespace Imis.Data.Models.EditDtos
{
    public class EditDepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
