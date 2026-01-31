using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaturamentoService.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "FaturamentoItemChamado",
                schema: "dbo",
                columns: table => new
                {
                    FaturamentoItemChamadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemChamadoId = table.Column<int>(type: "int", nullable: false),
                    PrecoUnitarioAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PercentualCobertura = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    PercentualBonusMulta = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Moeda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "BRL"),
                    EmitidaEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaturamentoItemChamado", x => x.FaturamentoItemChamadoId);
                    table.CheckConstraint("CK_Fat_Bonus", "[PercentualBonusMulta] >= -5 AND [PercentualBonusMulta] <= 5");
                    table.CheckConstraint("CK_Fat_Cobertura", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");
                    table.CheckConstraint("CK_Fat_Moeda", "[Moeda] = 'BRL'");
                    table.CheckConstraint("CK_Fat_PrecoUnitario", "[PrecoUnitarioAplicado] >= 0");
                    table.CheckConstraint("CK_Fat_ValorTotal", "[ValorTotal] >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "UX_FaturamentoItemChamado_Item",
                schema: "dbo",
                table: "FaturamentoItemChamado",
                column: "ItemChamadoId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FaturamentoItemChamado",
                schema: "dbo");
        }
    }
}
