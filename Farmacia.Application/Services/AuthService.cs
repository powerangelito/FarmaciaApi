using Microsoft.EntityFrameworkCore;
using Farmacia.Application.DTOs;
using Farmacia.Application.Interfaces;
using Farmacia.Infrastructure.Models;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Farmacia.Application.Services;

public class AuthService : IAuthService
{
    private readonly FarmaciaContext _context;
    private readonly IConfiguration _config;

    public AuthService(FarmaciaContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => (u.Email == loginDto.Username || u.Username == loginDto.Username) && u.Activo == true);

        if (usuario == null) return null;

        if (!VerificarPassword(loginDto.Password, usuario.Passwordhash)) return null;

        return new LoginResponseDto
        {
            Token = GenerarJwtToken(usuario),
            NombreCompleto = ConstruirNombreCompleto(usuario),
            Rol = usuario.Rol?.Nombrerol ?? string.Empty
        };
    }

    private string GenerarJwtToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Usuarioid.ToString()),
            new Claim(ClaimTypes.Name, ConstruirNombreCompleto(usuario)),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol?.Nombrerol ?? "Usuario")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static bool VerificarPassword(string plainPassword, byte[] hashedPasswordBytes)
    {
        var hashedPassword = Encoding.UTF8.GetString(hashedPasswordBytes);
        return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
    }

    private static string ConstruirNombreCompleto(Usuario usuario)
    {
        return string.Join(" ", new[] { usuario.Nombres, usuario.ApellidoPaterno, usuario.ApellidoMaterno }
            .Where(p => !string.IsNullOrWhiteSpace(p)));
    }
}