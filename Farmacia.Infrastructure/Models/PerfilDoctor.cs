using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farmacia.Infrastructure.Models;

[Table("perfiles_doctor")]
public partial class PerfilDoctor
{
    [Key]
    [Column("usuarioid")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Usuarioid { get; set; }

    [Required]
    [Column("cedula_profesional")]
    [StringLength(30)]
    public string CedulaProfesional { get; set; } = null!;

    [ForeignKey(nameof(Usuarioid))]
    public virtual Usuario Usuario { get; set; } = null!;
}