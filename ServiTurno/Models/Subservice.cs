using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiTurno.Models;

[Table("Subservice")]
public class Subservice
{
    [Key]
    public int SubserviceId { get; set; }

    public int ServiceId { get; set; }
    public virtual Service Service { get; set; } = null!;

    [Required, MaxLength(150)]
    public string SubserviceName { get; set; } = null!;

    [MaxLength(500)]
    public string? SubserviceDescription { get; set; }

    // Requerido para calcular EndUtc de las citas
    public int SubserviceDurationMin { get; set; } // > 0

    [Precision(18, 2)]
    public decimal? SubservicePrice { get; set; }

    // Opcionales útiles
    public int? BufferMin { get; set; }   // tiempo de limpieza entre citas
    public int? Capacity { get; set; }    // si atienden a varios a la vez

    public DateTime? SubserviceCreatedAt { get; set; }
    public DateTime? SubserviceLastUpdate { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}