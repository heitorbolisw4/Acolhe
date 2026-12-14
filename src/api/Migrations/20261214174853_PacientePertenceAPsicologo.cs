using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class PacientePertenceAPsicologo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PsicologoId",
                table: "Pacientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // pacientes que já existiam: herdam o psicologo da consulta mais antiga
            migrationBuilder.Sql("""
                UPDATE "Pacientes" p
                SET "PsicologoId" = c."PsicologoId"
                FROM (
                    SELECT DISTINCT ON ("PacienteId") "PacienteId", "PsicologoId"
                    FROM "Consultas"
                    ORDER BY "PacienteId", "Inicio"
                ) c
                WHERE c."PacienteId" = p."Id";
                """);

            // paciente sem consulta não tem como saber o dono: falha com mensagem clara em vez de erro de FK
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "Pacientes" WHERE "PsicologoId" = 0) THEN
                        RAISE EXCEPTION 'Há pacientes sem consulta: defina "PsicologoId" deles manualmente antes de aplicar esta migration.';
                    END IF;
                END $$;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_PsicologoId_Nome",
                table: "Pacientes",
                columns: new[] { "PsicologoId", "Nome" });

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Psicologos_PsicologoId",
                table: "Pacientes",
                column: "PsicologoId",
                principalTable: "Psicologos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Psicologos_PsicologoId",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_PsicologoId_Nome",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "PsicologoId",
                table: "Pacientes");
        }
    }
}
