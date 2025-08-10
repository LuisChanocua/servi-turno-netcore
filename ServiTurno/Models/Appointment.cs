using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using ServiTurno.Enum;

namespace ServiTurno.Models;

[Table("Appointment")]
public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }

    // Cliente que agenda
    [Required]
    public string UserInfoId { get; set; } = null!;
    public virtual UserInfo UserInfo { get; set; } = null!;

    // Subservicio reservado
    public int SubserviceId { get; set; }
    public virtual Subservice Subservice { get; set; } = null!;

    // Manejo de tiempo en UTC
    public DateTime StartUtc { get; set; }     // requerido
    public DateTime EndUtc { get; set; }       // StartUtc + Duration(+Buffer)

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

    [MaxLength(500)]
    public string? AppointmentDetails { get; set; }

    public DateTime AppointmentCreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AppointmentLastUpdate { get; set; } = DateTime.UtcNow;
}
