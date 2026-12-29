using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Farmacia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pacientes",
                columns: table => new
                {
                    pacienteid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    fechanacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    genero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pacientes_pkey", x => x.pacienteid);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    rolid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombrerol = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.rolid);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    usuarioid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    passwordhash = table.Column<byte[]>(type: "bytea", nullable: false),
                    rolid = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    ultimo_acceso = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("usuarios_pkey", x => x.usuarioid);
                    table.ForeignKey(
                        name: "fk_rol",
                        column: x => x.rolid,
                        principalTable: "roles",
                        principalColumn: "rolid");
                });

            migrationBuilder.CreateTable(
                name: "consultas",
                columns: table => new
                {
                    consultaid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pacienteid = table.Column<int>(type: "integer", nullable: true),
                    doctorid = table.Column<int>(type: "integer", nullable: true),
                    fechaconsulta = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    edad = table.Column<int>(type: "integer", nullable: true),
                    presionarterial = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    temperatura = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    peso = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    altura = table.Column<int>(type: "integer", nullable: true),
                    diagnostico = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("consultas_pkey", x => x.consultaid);
                    table.ForeignKey(
                        name: "consultas_doctorid_fkey",
                        column: x => x.doctorid,
                        principalTable: "usuarios",
                        principalColumn: "usuarioid");
                    table.ForeignKey(
                        name: "consultas_pacienteid_fkey",
                        column: x => x.pacienteid,
                        principalTable: "pacientes",
                        principalColumn: "pacienteid");
                });

            migrationBuilder.CreateTable(
                name: "perfiles_doctor",
                columns: table => new
                {
                    usuarioid = table.Column<int>(type: "integer", nullable: false),
                    cedula_profesional = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("perfiles_doctor_pkey", x => x.usuarioid);
                    table.ForeignKey(
                        name: "perfiles_doctor_usuarioid_fkey",
                        column: x => x.usuarioid,
                        principalTable: "usuarios",
                        principalColumn: "usuarioid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prescripciones",
                columns: table => new
                {
                    prescripcionid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    consultaid = table.Column<int>(type: "integer", nullable: true),
                    medicamento = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    dosis = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    periocidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("prescripciones_pkey", x => x.prescripcionid);
                    table.ForeignKey(
                        name: "prescripciones_consultaid_fkey",
                        column: x => x.consultaid,
                        principalTable: "consultas",
                        principalColumn: "consultaid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_consultas_doctorid",
                table: "consultas",
                column: "doctorid");

            migrationBuilder.CreateIndex(
                name: "IX_consultas_pacienteid",
                table: "consultas",
                column: "pacienteid");

            migrationBuilder.CreateIndex(
                name: "IX_prescripciones_consultaid",
                table: "prescripciones",
                column: "consultaid");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_rolid",
                table: "usuarios",
                column: "rolid");

            migrationBuilder.CreateIndex(
                name: "usuarios_email_key",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "usuarios_username_key",
                table: "usuarios",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "perfiles_doctor");

            migrationBuilder.DropTable(
                name: "prescripciones");

            migrationBuilder.DropTable(
                name: "consultas");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "pacientes");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
