using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class ConsultaSemSobreposicao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");

            migrationBuilder.Sql("""
                ALTER TABLE "Consultas"
                ADD CONSTRAINT consulta_sem_sobreposicao
                EXCLUDE USING gist(
                    "PsicologoId" WITH =,
                    tstzrange("Inicio", "Fim", '[)') WITH &&
                )
                WHERE ("Status" <> 'Cancelada');
                
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            
            ALTER TABLE "Consultas"
            DROP CONSTRAINT IF EXISTS
            consulta_sem_sobreposicao;
            
            """
            );
        }
    }
}
