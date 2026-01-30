using System;
using System.Collections.Generic;

namespace Imis.Data.Models;

public partial class AppointmentsDetail
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public string? Notes { get; set; }

    public string? Diagnosis { get; set; }

    public string? Recommendations { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;
}
