using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

[Table("consultas")]
public partial class Consulta
{
    [Key]
    [Column("consultaid")]
    public int Consultaid { get; set; }

    [Column("pacienteid")]
    public int? Pacienteid { get; set; }

    [Column("doctorid")]
    public int? Doctorid { get; set; }

    [Column("fechaconsulta", TypeName = "timestamp without time zone")]
    public DateTime? Fechaconsulta { get; set; }

    [Column("edad")]
    public int? Edad { get; set; }

    [Column("presionarterial")]
    [StringLength(20)]
    public string? Presionarterial { get; set; }

    [Column("temperatura")]
    [Precision(4, 2)]
    public decimal? Temperatura { get; set; }

    [Column("peso")]
    [Precision(5, 2)]
    public decimal? Peso { get; set; }

    [Column("altura")]
    public int? Altura { get; set; }

    [Column("diagnostico")]
    public string? Diagnostico { get; set; }

    [ForeignKey("Doctorid")]
    [InverseProperty("Consulta")]
    public virtual Usuario? Doctor { get; set; }

    [ForeignKey("Pacienteid")]
    [InverseProperty("Consulta")]
    public virtual Paciente? Paciente { get; set; }

    [InverseProperty("Consulta")]
    public virtual ICollection<Prescripcione> Prescripciones { get; set; } = new List<Prescripcione>();
}
