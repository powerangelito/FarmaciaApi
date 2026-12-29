using System.Security.Claims;
using Farmacia.Application.DTOs;
using Farmacia.Application.Interfaces;
using Farmacia.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Farmacia.Api.Controller;

[Authorize(Roles = Roles.Administrador)]
[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(IUsuarioService service, ILogger<UsuariosController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerUsuarios(CancellationToken cancellationToken)
    {
        var usuarios = await _service.ObtenerUsuariosAsync(cancellationToken);
        return Ok(usuarios);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerUsuario(int id, CancellationToken cancellationToken)
    {
        var usuario = await _service.ObtenerUsuarioAsync(id, cancellationToken);

        if (usuario == null)
            return NotFound(new { message = "Usuario no encontrado." });

        return Ok(usuario);
    }

    [HttpGet("roles")]
    public async Task<IActionResult> ObtenerRoles(CancellationToken cancellationToken)
    {
        var roles = await _service.ObtenerRolesAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegisterDto dto, CancellationToken cancellationToken)
    {
        return await EjecutarAsync(async () =>
        {
            var id = await _service.RegistrarAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(ObtenerUsuario), new { id }, new
            {
                message = "Usuario registrado correctamente.",
                usuarioid = id
            });
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, UpdateUsuarioDto dto, CancellationToken cancellationToken)
    {
        if (!TryObtenerUsuarioActual(out var usuarioActualId))
            return Unauthorized();

        return await EjecutarAsync(async () =>
        {
            await _service.ActualizarAsync(id, usuarioActualId, dto, cancellationToken);

            return Ok(new { message = "Usuario actualizado correctamente." });
        });
    }

    [HttpPatch("{id:int}/estatus")]
    public async Task<IActionResult> CambiarEstatus(int id, UsuarioEstatusDto dto, CancellationToken cancellationToken)
    {
        if (!TryObtenerUsuarioActual(out var usuarioActualId))
            return Unauthorized();

        return await EjecutarAsync(async () =>
        {
            await _service.CambiarEstatusAsync(id, usuarioActualId, dto.Activo!.Value, cancellationToken);

            return Ok(new
            {
                message = dto.Activo == true
                    ? "Usuario activado correctamente."
                    : "Usuario desactivado correctamente."
            });
        });
    }

    [HttpPatch("{id:int}/password")]
    public async Task<IActionResult> RestablecerPassword(int id, ResetPasswordDto dto, CancellationToken cancellationToken)
    {
        return await EjecutarAsync(async () =>
        {
            await _service.RestablecerPasswordAsync(id, dto, cancellationToken);

            return Ok(new { message = "Contraseña actualizada correctamente." });
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        if (!TryObtenerUsuarioActual(out var usuarioActualId))
            return Unauthorized();

        return await EjecutarAsync(async () =>
        {
            await _service.CambiarEstatusAsync(id, usuarioActualId, false, cancellationToken);

            return Ok(new { message = "Usuario desactivado correctamente." });
        });
    }

    private bool TryObtenerUsuarioActual(out int usuarioId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out usuarioId);
    }

    private async Task<IActionResult> EjecutarAsync(Func<Task<IActionResult>> accion)
    {
        try
        {
            return await accion();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException postgres && postgres.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Conflict(new { message = "Ya existe un usuario con los datos proporcionados." });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante la administración de usuarios.");

            return StatusCode(500, new
            {
                message = "Ocurrió un error interno al procesar la solicitud."
            });
        }
    }
}