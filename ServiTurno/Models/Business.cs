using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiTurno.Models;

[Table("Business")]
public class Business
{
    [Key]
    public int BusinessId { get; set; }

    [Required, MaxLength(150)]
    public string BusinessName { get; set; } = null!;

    [Required, MaxLength(500)]
    public string BusinessDescription { get; set; } = null!;

    [MaxLength(200)]
    public string? BusinessEmail { get; set; }

    [Required, MaxLength(30)]
    public string BusinessPhoneNumber { get; set; } = null!;

    [MaxLength(300)]
    public string? BusinessAddress { get; set; }

    [MaxLength(500)]
    public string? BusinessImageUrl { get; set; }

    public DateTime BusinessCreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? BusinessLastUpdate { get; set; }

    // Dueño principal (si luego quieres multi-dueño, se cambia por tabla puente)
    [Required]
    public string UserId { get; set; } = null!;
    [ForeignKey(nameof(UserId))]
    public virtual UserInfo UserInfo { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
