using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiTurno.Models;

[Table("Service")]
public class Service
{
    [Key]
    public int ServiceId { get; set; }

    public int BusinessId { get; set; }
    public virtual Business Business { get; set; } = null!;

    [Required, MaxLength(150)]
    public string ServiceName { get; set; } = null!;

    [MaxLength(500)]
    public string? ServiceDescription { get; set; }

    public DateTime? ServiceCreatedAt { get; set; }
    public DateTime? ServiceLastUpdate { get; set; }

    public virtual ICollection<Subservice> Subservices { get; set; } = new List<Subservice>();
}
