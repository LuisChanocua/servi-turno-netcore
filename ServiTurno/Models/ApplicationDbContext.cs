using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace ServiTurno.Models;

public class ApplicationDbContext : IdentityDbContext<UserInfo>
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Subservice> Subservices { get; set; }

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);

        // USERINFO
        model.Entity<UserInfo>(e =>
        {
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.City).HasMaxLength(80);
            e.Property(x => x.State).HasMaxLength(80);
            e.Property(x => x.Address).HasMaxLength(200);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // BUSINESS
        model.Entity<Business>(e =>
        {
            e.Property(x => x.BusinessName).IsRequired().HasMaxLength(150);
            e.Property(x => x.BusinessDescription).IsRequired().HasMaxLength(500);
            e.Property(x => x.BusinessEmail).HasMaxLength(200);
            e.Property(x => x.BusinessPhoneNumber).IsRequired().HasMaxLength(30);
            e.Property(x => x.BusinessAddress).HasMaxLength(300);
            e.Property(x => x.BusinessImageUrl).HasMaxLength(500);
            e.Property(x => x.BusinessCreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relación: Business (N) -> (1) UserInfo (Dueño)
            e.HasOne(b => b.UserInfo)
             .WithMany(u => u.Businesses)
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.Restrict);

            // Evita duplicar nombre de negocio por dueño
            e.HasIndex(b => new { b.UserId, b.BusinessName }).IsUnique();
        });

        // SERVICE
        model.Entity<Service>(e =>
        {
            e.Property(x => x.ServiceName).HasMaxLength(150);
            e.Property(x => x.ServiceDescription).HasMaxLength(500);

            // Relación: Service (N) -> (1) Business
            e.HasOne(s => s.Business)
             .WithMany(b => b.Services)
             .HasForeignKey(s => s.BusinessId)
             .OnDelete(DeleteBehavior.Cascade);

            // Nombre de servicio único por negocio
            e.HasIndex(s => new { s.BusinessId, s.ServiceName }).IsUnique();
        });

        // SUBSERVICE
        model.Entity<Subservice>(e =>
        {
            e.Property(x => x.SubserviceName).HasMaxLength(150);
            e.Property(x => x.SubserviceDescription).HasMaxLength(500);
            e.Property(x => x.SubservicePrice).HasPrecision(18, 2);

            // Relación: Subservice (N) -> (1) Service
            e.HasOne(ss => ss.Service)
             .WithMany(s => s.Subservices)
             .HasForeignKey(ss => ss.ServiceId)
             .OnDelete(DeleteBehavior.Cascade);

            // Nombre de subservicio único por servicio
            e.HasIndex(ss => new { ss.ServiceId, ss.SubserviceName }).IsUnique();
        });

        // APPOINTMENT
        model.Entity<Appointment>(e =>
        {
            // Reglas básicas
            e.Property(a => a.AppointmentDetails).HasMaxLength(500);
            e.Property(a => a.AppointmentCreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.Property(a => a.AppointmentLastUpdate);

            // Enum legible en DB
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

            // FKs (restringimos cascade para no borrar citas por accidente)
            e.HasOne(a => a.UserInfo)
             .WithMany(u => u.Appointments)
             .HasForeignKey(a => a.UserInfoId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.Subservice)
             .WithMany(s => s.Appointments)
             .HasForeignKey(a => a.SubserviceId)
             .OnDelete(DeleteBehavior.Restrict);

            // Índice único: evita doble booking por subservicio en el mismo instante
            e.HasIndex(a => new { a.SubserviceId, a.StartUtc }).IsUnique();

            // (Opcional) Índice para buscar rápido la agenda de un usuario
            e.HasIndex(a => new { a.UserInfoId, a.StartUtc });

            // (Opcional pero recomendado) Check constraint: EndUtc > StartUtc
            e.ToTable(tb => tb.HasCheckConstraint("CK_Appointment_TimeRange", "[EndUtc] > [StartUtc]"));
        });
    }
}
