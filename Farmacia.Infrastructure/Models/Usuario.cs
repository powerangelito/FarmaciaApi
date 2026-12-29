using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

[Table("usuarios")]
[Index("Email", Name = "usuarios_email_key", IsUnique = true)]
[Index("Username", Name = "usuarios_username_key", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("usuarioid")]
    public int Usuarioid { get; set; }

    [Column("username")]
    [StringLength(50)]
    public string Username { get; set; } = null!;

    [Column("nombres")]
    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [Column("apellido_paterno")]
    [StringLength(100)]
    public string ApellidoPaterno { get; set; } = null!;

    [Column("apellido_materno")]
    [StringLength(100)]
    public string? ApellidoMaterno { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Column("passwordhash")]
    public byte[] Passwordhash { get; set; } = null!;

    [Column("rolid")]
    public int Rolid { get; set; }

    [Column("activo")]
    public bool? Activo { get; set; }

    [Column("ultimo_acceso", TypeName = "timestamp without time zone")]
    public DateTime? UltimoAcceso { get; set; }

    [InverseProperty("Doctor")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    [ForeignKey("Rolid")]
    [InverseProperty("Usuarios")]
    public virtual Role Rol { get; set; } = null!;

    [InverseProperty(nameof(PerfilDoctor.Usuario))]
    public virtual PerfilDoctor? PerfilDoctor { get; set; }
}
