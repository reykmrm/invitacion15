using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Restaurante.Models.Tables;

[Table("invitados")]
public partial class Invitado
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [Column("telefono")]
    [StringLength(20)]
    public string? Telefono { get; set; }

    [Column("cancion")]
    [StringLength(200)]
    public string? Cancion { get; set; }

    [Column("acompanantede")]
    public int? Acompanantede { get; set; }

    [Column("fecha_registro", TypeName = "datetime")]
    public DateTime FechaRegistro { get; set; }

    [ForeignKey("Acompanantede")]
    [InverseProperty("InverseAcompanantedeNavigation")]
    public virtual Invitado? AcompanantedeNavigation { get; set; }

    [InverseProperty("AcompanantedeNavigation")]
    public virtual ICollection<Invitado> InverseAcompanantedeNavigation { get; set; } = new List<Invitado>();
}
