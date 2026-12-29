using System.Text;
using System.Security.Claims;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using Farmacia.Application.Services;
using Microsoft.IdentityModel.Tokens;
using Farmacia.Infrastructure.Models;
using Farmacia.Application.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "FrontendCorsPolicy";

// 1. Obtener la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration.GetConnectionString("PostgresConnection")
    ?? throw new InvalidOperationException("No se encontró una cadena de conexión válida.");

// 2. Inyectar el DbContext usando Npgsql (PostgreSQL)
builder.Services.AddDbContext<FarmaciaContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// 3. Configurar autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("No se encontró Jwt:Key en la configuración.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var usuarioIdClaim = context.Principal?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            var rolClaim = context.Principal?
                .FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(usuarioIdClaim, out var usuarioId))
            {
                context.Fail("Token inválido.");
                return;
            }

            var db = context.HttpContext.RequestServices
                .GetRequiredService<FarmaciaContext>();

            var usuario = await db.Usuarios
                .AsNoTracking()
                .Where(u => u.Usuarioid == usuarioId)
                .Select(u => new
                {
                    u.Activo,
                    Rol = u.Rol.Nombrerol
                })
                .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

            if (usuario == null || usuario.Activo != true)
            {
                context.Fail("Usuario inactivo o inexistente.");
                return;
            }

            if (usuario.Rol != rolClaim)
            {
                context.Fail("Los permisos del usuario han cambiado.");
            }
        }
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT. Ejemplo: Bearer eyJhbGciOi..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddScoped<IConsultaService, ConsultaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        Console.WriteLine("--> Iniciando verificación de migraciones y seed...");
        var context = services.GetRequiredService<FarmaciaContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
            Console.WriteLine("--> Migraciones aplicadas exitosamente.");
        }
        else
        {
            Console.WriteLine("--> No hay migraciones pendientes.");
        }

        await SeedData.Initialize(services, context);
        Console.WriteLine("--> Siembra de datos (Roles/Admin) completada o ya existente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Error crítico durante inicialización: {ex}");
    }
}


app.Run();
