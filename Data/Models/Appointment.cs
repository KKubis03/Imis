namespace Imis.Data.Models;

public partial class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public int AppointmentStatusId { get; set; }

    public int AppointmentTypeId { get; set; }

    public decimal? UnitPrice { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }

    public virtual AppointmentStatus AppointmentStatus { get; set; } = null!;

    public virtual AppointmentDetails AppointmentDetails { get; set; } = null!;

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual AppointmentType AppointmentType { get; set; } = null!;
}
