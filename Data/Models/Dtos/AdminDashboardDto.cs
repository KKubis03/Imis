using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Imis.Data.Models.Dtos
{
    public class AdminDashboardDto
    {
        public int Users { get; set; }
        public int AppointmentTypes { get; set; }
        public int Discounts { get; set; }
        public int PaymentMethods { get; set; }
        public int Departments { get; set; }
        public int Specializations { get; set; }
        public int Roles { get; set; }
        public List<string> PaymentMethodsList { get; set; } = new List<string>();
        public List<string> RolesList { get; set; } = new List<string>();
    }
}
