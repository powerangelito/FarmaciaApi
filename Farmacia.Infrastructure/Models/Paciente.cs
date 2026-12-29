using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

[Table("pacientes")]
public partial class Paciente
{
    [Key]
    [Column("pacienteid")]
    public int Pacienteid { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("fechanacimiento")]
    public DateOnly? Fechanacimiento { get; set; }

    [Column("genero")]
    [StringLength(20)]
    public string? Genero { get; set; }

    [InverseProperty("Paciente")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();
}
