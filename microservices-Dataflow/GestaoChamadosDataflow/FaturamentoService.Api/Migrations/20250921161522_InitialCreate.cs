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
                name: "BonusMulta",
                schema: "dbo",
                columns: table => new
                {
                    BonusMultaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    DataInicioPeriodo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFimPeriodo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Percentual = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonusMulta", x => x.BonusMultaId);
                    table.CheckConstraint("CK_BonusMulta_Percentual", "[Percentual] >= -5 AND [Percentual] <= 5");
                    table.CheckConstraint("CK_BonusMulta_Periodo", "[DataInicioPeriodo] <= [DataFimPeriodo]");
                });

            migrationBuilder.CreateTable(
                name: "CoberturaContrato",
                schema: "dbo",
                columns: table => new
                {
                    CoberturaContratoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SistemaId = table.Column<int>(type: "int", nullable: false),
                    ServicoId = table.Column<int>(type: "int", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    PercentualCobertura = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoberturaContrato", x => x.CoberturaContratoId);
                    table.CheckConstraint("CK_CoberturaContrato_Percentual", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");
                });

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

            migrationBuilder.CreateTable(
                name: "PrecoEquipamento",
                schema: "dbo",
                columns: table => new
                {
                    PrecoEquipamentoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipamentoId = table.Column<int>(type: "int", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Moeda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "BRL"),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrecoEquipamento", x => x.PrecoEquipamentoId);
                    table.CheckConstraint("CK_PrecoEquipamento_Moeda", "[Moeda] = 'BRL'");
                    table.CheckConstraint("CK_PrecoEquipamento_Valor", "[Valor] >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "UX_BonusMulta_Periodo",
                schema: "dbo",
                table: "BonusMulta",
                columns: new[] { "FornecedorId", "DataInicioPeriodo", "DataFimPeriodo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Cobertura_Ativa",
                schema: "dbo",
                table: "CoberturaContrato",
                columns: new[] { "SistemaId", "ServicoId", "FornecedorId" },
                unique: true,
                filter: "[Ativo] = 1");

            migrationBuilder.CreateIndex(
                name: "UX_FaturamentoItemChamado_Item",
                schema: "dbo",
                table: "FaturamentoItemChamado",
                column: "ItemChamadoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Preco_Equip_For_Ativo",
                schema: "dbo",
                table: "PrecoEquipamento",
                columns: new[] { "EquipamentoId", "FornecedorId" },
                unique: true,
                filter: "[Ativo] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonusMulta",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "CoberturaContrato",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "FaturamentoItemChamado",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PrecoEquipamento",
                schema: "dbo");
        }
    }
}
