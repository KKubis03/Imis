namespace Imis.Data.Models.Dtos
{
    public class AdminDashboardDto
    {
        public int Users { get; set; }
        public int Doctors { get; set; }
        public int Patients { get; set; }
        public int Departments { get; set; }
        public List<UserDto> UsersList { get; set; } = new List<UserDto>();
        public List<string> RolesList { get; set; } = new List<string>();
    }
}
