using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Imis.Data.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Pesel { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Gender { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }
    public string? UserId { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual IdentityUser? User { get; set; }
}
