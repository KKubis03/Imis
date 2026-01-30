using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Imis.Data.Models;

public partial class MyDbContext : IdentityDbContext<IdentityUser>
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentType> AppointmentTypes { get; set; }

    public virtual DbSet<AppointmentsDetail> AppointmentsDetails { get; set; }

    public virtual DbSet<AppointmentsStatus> AppointmentsStatuses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<DocsTemplate> DocsTemplates { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorSchedule> DoctorSchedules { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceItem> InvoiceItems { get; set; }

    public virtual DbSet<InvoiceStatus> InvoiceStatuses { get; set; }

    public virtual DbSet<InvoiceDetail> InvoiceDetails { get; set; }

    public virtual DbSet<ClinicInfo> ClinicInfo { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentsMethods { get; set; }

    public virtual DbSet<PriceList> PriceLists { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Specialization> Specializations { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Appointm__3214EC07A3431208");

            entity.Property(e => e.AppointmentDate).HasColumnType("datetime");
            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.AppointmentStatus).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.AppointmentStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Appoi__5070F446");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Docto__4E88ABD4");

            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Patie__4D94879B");
        });

        modelBuilder.Entity<AppointmentsDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Appointm__3214EC07AEB1D5B0");

            entity.ToTable("Appointments_Details");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Diagnosis).HasMaxLength(500);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Recommendations).HasMaxLength(500);

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentsDetails)
                .HasForeignKey(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Appoi__534D60F1");
        });

        modelBuilder.Entity<AppointmentsStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Appointm__3214EC07A681EF93");

            entity.ToTable("Appointments_Statuses");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.StatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC071A38EFF6");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Discount__3214EC070C264F7C");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Percentage).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<DocsTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Docs_Tem__3214EC07343941E7");

            entity.ToTable("Docs_Templates");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.FilePath).HasMaxLength(300);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.TemplateType).HasMaxLength(50);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Doctors__3214EC075E532A87");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.UserId).HasMaxLength(450);

            entity.HasOne(d => d.Department).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doctors__Departm__48CFD27E");

            entity.HasOne(d => d.Specialization).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doctors__Special__47DBAE45");

        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorSc__3214EC077B837D9F");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorSchedules)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DoctorSch__Docto__2DE6D218");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Invoices__3214EC07DED8C130");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.Discount).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.DiscountId)
                .HasConstraintName("FK__Invoices__Discou__6D0D32F4");

            entity.HasOne(d => d.InvoiceStatus).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.InvoiceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoices__Invoic__6C190EBB");

            entity.HasOne(i => i.InvoiceDetail).WithOne(d => d.Invoice)
                .HasForeignKey<InvoiceDetail>(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__InvoiceD__Invoi__70DDC3D8");
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Invoice___3214EC077E31991F");

            entity.ToTable("Invoice_Items");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoice_I__Invoi__6FE99F9F");
        });

        modelBuilder.Entity<InvoiceStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Invoice___3214EC07F6881732");

            entity.ToTable("Invoice_Statuses");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.StatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patients__3214EC07D035DEBD");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Pesel)
                .HasMaxLength(11)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PESEL");
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.UserId).HasMaxLength(450);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC07F43B1492");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payments__Paymen__778AC167");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC0748877E3F");

            entity.ToTable("Payments_Methods");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.MethodName).HasMaxLength(100);
        });

        modelBuilder.Entity<PriceList>(entity =>
        {
            entity.HasIndex(p => p.AppointmentTypeId)
                  .IsUnique()
                  .HasFilter("[IsActive] = 1");

            entity.HasKey(e => e.Id).HasName("PK__PriceLis__3214EC0767B7E955");

            entity.ToTable("PriceList");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Settings__3214EC073A24ADA8");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.SettingKey).HasMaxLength(100);
            entity.Property(e => e.SettingValue).HasMaxLength(300);
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Speciali__3214EC079B5925CC");

            entity.Property(e => e.CreationDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.EditDateTime).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
