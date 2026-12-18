using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class StatusValorEPagoEmDoPagamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "PagoEm",
                table: "Pagamentos",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Pagamentos",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Valor",
                table: "Pagamentos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // pagamentos sem data (DateTime.MinValue = -infinity no Postgres) estão em aberto
            migrationBuilder.Sql("""UPDATE "Pagamentos" SET "PagoEm" = NULL, "Status" = 'EmAberto' WHERE "PagoEm" = '-infinity';""");

            // os demais já eram criados com a data do pagamento: estão quitados
            migrationBuilder.Sql("""UPDATE "Pagamentos" SET "Status" = 'Realizado' WHERE "Status" = '';""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // sem isso o NOT NULL falha nas linhas que ficaram null
            migrationBuilder.Sql("""UPDATE "Pagamentos" SET "PagoEm" = '-infinity' WHERE "PagoEm" IS NULL;""");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "Valor",
                table: "Pagamentos");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PagoEm",
                table: "Pagamentos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
