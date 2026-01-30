using System;
using System.Collections.Generic;

namespace Imis.Data.Models;

public partial class Specialization
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
