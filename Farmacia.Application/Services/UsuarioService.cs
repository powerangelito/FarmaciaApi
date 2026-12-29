using System.Text;
using System.Linq.Expressions;
using Farmacia.Application.DTOs;
using Farmacia.Application.Interfaces;
using Farmacia.Domain.Constants;
using Farmacia.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly FarmaciaContext _context;

    public UsuarioService(FarmaciaContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<Usuario, UsuarioResponseDto>> Proyeccion = u => new UsuarioResponseDto
    {
        Usuarioid = u.Usuarioid,
        Username = u.Username,
        Nombres = u.Nombres,
        ApellidoPaterno = u.ApellidoPaterno,
        ApellidoMaterno = u.ApellidoMaterno,
        NombreCompleto = (u.Nombres + " " + u.ApellidoPaterno + " " + (u.ApellidoMaterno ?? "")).Trim(),
        Email = u.Email,
        Rolid = u.Rolid,
        Rol = u.Rol.Nombrerol,
        Activo = u.Activo == true,
        CedulaProfesional = u.PerfilDoctor != null
            ? u.PerfilDoctor.CedulaProfesional
            : null,
        UltimoAcceso = u.UltimoAcceso
    };

    public async Task<List<UsuarioResponseDto>> ObtenerUsuariosAsync(CancellationToken cancellationToken)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(Proyeccion)
            .ToListAsync(cancellationToken);
    }

    public async Task<UsuarioResponseDto?> ObtenerUsuarioAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Usuarioid == id)
            .Select(Proyeccion)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<RolResponseDto>> ObtenerRolesAsync(CancellationToken cancellationToken)
    {
        return await _context.Roles
            .AsNoTracking()
            .OrderBy(r => r.Nombrerol)
            .Select(r => new RolResponseDto
            {
                Rolid = r.Rolid,
                NombreRol = r.Nombrerol
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<int> RegistrarAsync(RegisterDto dto, CancellationToken cancellationToken)
    {
        var rol = await ValidarDatosAsync(dto, null, cancellationToken);

        var usuario = new Usuario
        {
            Username = dto.Username.Trim(),
            Nombres = dto.Nombres.Trim(),
            ApellidoPaterno = dto.ApellidoPaterno.Trim(),
            ApellidoMaterno = dto.ApellidoMaterno?.Trim(),
            Email = dto.Email.Trim(),
            Rolid = dto.Rolid,
            Activo = true,
            Passwordhash = GenerarPasswordHash(dto.Password)
        };

        if (rol.Nombrerol == Roles.Doctor)
        {
            usuario.PerfilDoctor = new PerfilDoctor
            {
                CedulaProfesional = dto.CedulaProfesional!.Trim()
            };
        }

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync(cancellationToken);

        return usuario.Usuarioid;
    }

    public async Task ActualizarAsync(int id, int usuarioActualId, UpdateUsuarioDto dto, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.PerfilDoctor)
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Usuarioid == id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        var rol = await ValidarDatosAsync(dto, id, cancellationToken);

        if (id == usuarioActualId && usuario.Rolid != dto.Rolid)
        {
            throw new InvalidOperationException("No puedes modificar tu propio rol.");
        }

        usuario.Username = dto.Username.Trim();
        usuario.Nombres = dto.Nombres.Trim();
        usuario.ApellidoPaterno = dto.ApellidoPaterno.Trim();
        usuario.ApellidoMaterno = dto.ApellidoMaterno?.Trim();
        usuario.Email = dto.Email.Trim();
        usuario.Rolid = dto.Rolid;

        if (rol.Nombrerol == Roles.Doctor)
        {
            if (usuario.PerfilDoctor == null)
            {
                usuario.PerfilDoctor = new PerfilDoctor
                {
                    Usuarioid = usuario.Usuarioid,
                    CedulaProfesional = dto.CedulaProfesional!.Trim()
                };
            }
            else
            {
                usuario.PerfilDoctor.CedulaProfesional = dto.CedulaProfesional!.Trim();
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task CambiarEstatusAsync(int id, int usuarioActualId, bool activo, CancellationToken cancellationToken)
    {
        if (id == usuarioActualId && !activo)
        {
            throw new InvalidOperationException("No puedes desactivar tu propio usuario.");
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Usuarioid == id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        usuario.Activo = activo;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RestablecerPasswordAsync(int id, ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Usuarioid == id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        usuario.Passwordhash = GenerarPasswordHash(dto.Password);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Role> ValidarDatosAsync(UsuarioBaseDto dto, int? usuarioId, CancellationToken cancellationToken)
    {
        var username = dto.Username.Trim();
        var email = dto.Email.Trim();

        var usernameExiste = await _context.Usuarios.AnyAsync(
            u => u.Username == username && u.Usuarioid != usuarioId,
            cancellationToken);

        if (usernameExiste)
        {
            throw new InvalidOperationException("El nombre de usuario ya existe.");
        }

        var emailExiste = await _context.Usuarios.AnyAsync(
            u => u.Email == email && u.Usuarioid != usuarioId,
            cancellationToken);

        if (emailExiste)
        {
            throw new InvalidOperationException("El correo electrónico ya existe.");
        }

        var rol = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Rolid == dto.Rolid, cancellationToken)
            ?? throw new InvalidOperationException("El rol seleccionado no existe.");

        if (rol.Nombrerol == Roles.Doctor && string.IsNullOrWhiteSpace(dto.CedulaProfesional))
        {
            throw new InvalidOperationException("La cédula profesional es obligatoria para el rol de Doctor.");
        }

        return rol;
    }

    private static byte[] GenerarPasswordHash(string password)
    {
        if (Encoding.UTF8.GetByteCount(password) > 72)
        {
            throw new InvalidOperationException("La contraseña no debe superar los 72 bytes.");
        }

        return Encoding.UTF8.GetBytes(BCrypt.Net.BCrypt.HashPassword(password));
    }
}