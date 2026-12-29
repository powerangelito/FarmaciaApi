using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Farmacia.Infrastructure.Models;

public partial class FarmaciaContext : DbContext
{
    public FarmaciaContext()
    {
    }

    public FarmaciaContext(DbContextOptions<FarmaciaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Consulta> Consultas { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<Prescripcione> Prescripciones { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<PerfilDoctor> PerfilesDoctor { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Consulta>(entity =>
        {
            entity.HasKey(e => e.Consultaid).HasName("consultas_pkey");

            entity.Property(e => e.Fechaconsulta).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Consulta).HasConstraintName("consultas_doctorid_fkey");

            entity.HasOne(d => d.Paciente).WithMany(p => p.Consulta).HasConstraintName("consultas_pacienteid_fkey");
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.Pacienteid).HasName("pacientes_pkey");
        });

        modelBuilder.Entity<Prescripcione>(entity =>
        {
            entity.HasKey(e => e.Prescripcionid).HasName("prescripciones_pkey");

            entity.HasOne(d => d.Consulta).WithMany(p => p.Prescripciones).HasConstraintName("prescripciones_consultaid_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Rolid).HasName("roles_pkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Usuarioid).HasName("usuarios_pkey");

            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rol");
        });

        modelBuilder.Entity<PerfilDoctor>(entity =>
        {
            entity.HasKey(e => e.Usuarioid)
                .HasName("perfiles_doctor_pkey");

            entity.Property(e => e.Usuarioid)
                .ValueGeneratedNever();

            entity.HasOne(d => d.Usuario)
                .WithOne(p => p.PerfilDoctor)
                .HasForeignKey<PerfilDoctor>(d => d.Usuarioid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("perfiles_doctor_usuarioid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
