namespace Imis.Data.Models.Dtos
{
    public class UserDto
    {
        public string Id {  get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
    }
}
