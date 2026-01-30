using System;
using System.Collections.Generic;

namespace Imis.Data.Models;

public partial class Invoice
{
    public int Id { get; set; }
    public int? AppointmentId { get; set; }
    public int InvoiceStatusId { get; set; }
    public int? DiscountId { get; set; }
    public string InvoiceNumber { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? PaymentDate { get; set; }
    public int PaymentMethodId { get; set; }
    public decimal TotalNet { get; set; }
    public decimal TotalVat { get; set; }
    public decimal TotalGross { get; set; }
    public decimal TotalDiscountAmount { get; set; }
    public string Currency { get; set; }
    public DateTime CreationDateTime { get; set; }
    public DateTime? EditDateTime { get; set; }
    public DateTime? DeleteDateTime { get; set; }
    public bool IsActive { get; set; } = true;
    public virtual Discount? Discount { get; set; }
    public virtual InvoiceStatus InvoiceStatus { get; set; } = null!;
    public virtual Appointment Appointment { get; set; } = null!;
    public virtual PaymentMethod PaymentMethod { get; set; } = null!;
    public virtual InvoiceDetail InvoiceDetail { get; set; } = null!;
    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
}
