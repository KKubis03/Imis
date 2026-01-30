using System;
using System.Collections.Generic;

namespace Imis.Data.Models;

public partial class PriceList
{
    public int Id { get; set; }

    public int AppointmentTypeId { get; set; }

    public decimal Price { get; set; }

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }

    public virtual AppointmentType AppointmentType { get; set; } = null!;
}
