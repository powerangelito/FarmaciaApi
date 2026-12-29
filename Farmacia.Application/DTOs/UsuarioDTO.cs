using System.ComponentModel.DataAnnotations;

namespace Farmacia.Application.DTOs;

public class UsuarioBaseDto
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
    [StringLength(100)]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ApellidoMaterno { get; set; }

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un rol válido.")]
    public int Rolid { get; set; }

    [StringLength(30)]
    public string? CedulaProfesional { get; set; }
}

public class RegisterDto : UsuarioBaseDto
{
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string Password { get; set; } = string.Empty;
}

public class UpdateUsuarioDto : UsuarioBaseDto
{
}

public class UsuarioEstatusDto
{
    [Required]
    public bool? Activo { get; set; }
}

public class ResetPasswordDto
{
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string Password { get; set; } = string.Empty;
}

public class UsuarioResponseDto
{
    public int Usuarioid { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Rolid { get; set; }
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public string? CedulaProfesional { get; set; }
    public DateTime? UltimoAcceso { get; set; }
}

public class RolResponseDto
{
    public int Rolid { get; set; }
    public string NombreRol { get; set; } = string.Empty;
}