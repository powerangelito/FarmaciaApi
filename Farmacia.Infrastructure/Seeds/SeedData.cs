using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Farmacia.Infrastructure.Models;
using BCrypt.Net;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider, FarmaciaContext context)
    {
        string[] rolesDefinidos = { "Administrador", "Doctor", "Cajero" };

        foreach (var rolNombre in rolesDefinidos)
        {
            if (!await context.Roles.AnyAsync(r => r.Nombrerol == rolNombre))
            {
                context.Roles.Add(new Role { Nombrerol = rolNombre });
            }
        }
        await context.SaveChangesAsync();

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Nombrerol == "Administrador");
        if (adminRole == null)
        {
            throw new InvalidOperationException("No se pudo resolver el rol 'Administrador' durante la siembra.");
        }

        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        // 2. Asegurar que exista el Admin
        var adminUsername = configuration["AdminSettings:DefaultUsername"] ?? "admin";
        var adminEmail = configuration["AdminSettings:DefaultEmail"] ?? "admin@farmacia.com";

        if (!await context.Usuarios.AnyAsync(u => u.Email == adminEmail || u.Username == adminUsername))
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(configuration["AdminSettings:DefaultPassword"] ?? "09876");
            byte[] passwordBytes = Encoding.UTF8.GetBytes(hashedPassword);

            var adminUser = new Usuario
            {
                Username = adminUsername,
                Nombres = configuration["AdminSettings:DefaultName"] ?? "Administrador del Sistema",
                ApellidoPaterno = configuration["AdminSettings:DefaultApellidoPaterno"] ?? "ApellidoPaterno",
                ApellidoMaterno = configuration["AdminSettings:DefaultApellidoMaterno"] ?? "ApellidoMaterno",
                Email = adminEmail,
                Rolid = adminRole.Rolid,
                Activo = true,
                Passwordhash = passwordBytes,
                UltimoAcceso = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
            };

            context.Usuarios.Add(adminUser);
            await context.SaveChangesAsync();
        }
    }
}