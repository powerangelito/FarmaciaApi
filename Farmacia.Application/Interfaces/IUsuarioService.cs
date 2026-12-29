using Farmacia.Application.DTOs;

namespace Farmacia.Application.Interfaces;

public interface IUsuarioService
{
    Task<List<UsuarioResponseDto>> ObtenerUsuariosAsync(CancellationToken cancellationToken);

    Task<UsuarioResponseDto?> ObtenerUsuarioAsync(int id, CancellationToken cancellationToken);

    Task<List<RolResponseDto>> ObtenerRolesAsync(CancellationToken cancellationToken);

    Task<int> RegistrarAsync(RegisterDto dto, CancellationToken cancellationToken);

    Task ActualizarAsync(int id, int usuarioActualId, UpdateUsuarioDto dto, CancellationToken cancellationToken);

    Task CambiarEstatusAsync(int id, int usuarioActualId, bool activo, CancellationToken cancellationToken);

    Task RestablecerPasswordAsync(int id, ResetPasswordDto dto, CancellationToken cancellationToken);
}