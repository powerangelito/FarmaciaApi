using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

[Table("prescripciones")]
public partial class Prescripcione
{
    [Key]
    [Column("prescripcionid")]
    public int Prescripcionid { get; set; }

    [Column("consultaid")]
    public int? Consultaid { get; set; }

    [Column("medicamento")]
    [StringLength(200)]
    public string Medicamento { get; set; } = null!;

    [Column("dosis")]
    [StringLength(100)]
    public string? Dosis { get; set; }

    [Column("periocidad")]
    [StringLength(100)]
    public string? Periocidad { get; set; }

    [ForeignKey("Consultaid")]
    [InverseProperty("Prescripciones")]
    public virtual Consulta? Consulta { get; set; }
}
