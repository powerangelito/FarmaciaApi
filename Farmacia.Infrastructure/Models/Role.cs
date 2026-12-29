using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

[Table("roles")]
public partial class Role
{
    [Key]
    [Column("rolid")]
    public int Rolid { get; set; }

    [Column("nombrerol")]
    [StringLength(50)]
    public string Nombrerol { get; set; } = null!;

    [InverseProperty("Rol")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
