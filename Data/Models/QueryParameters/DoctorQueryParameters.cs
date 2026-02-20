namespace Imis.Data.Models.QueryParameters
{
    public class DoctorQueryParameters : PagedQueryParameters
    {
        public int? DepartmentId { get; set; }
        public int? SpecializationId { get; set; }
    }
}
