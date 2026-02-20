
namespace Imis.Data.Models.Helpers
{
    public class DepartmentWithDoctorsDto
    {
        public string DepartmentName { get; set; }
        public List<DoctorListItemDto> Doctors { get; set; }
    }
}
