using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoChamados.Data.Migrations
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
                name: "Chamado",
                schema: "dbo",
                columns: table => new
                {
                    ChamadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SistemaId = table.Column<int>(type: "int", nullable: false),
                    ServicoId = table.Column<int>(type: "int", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DataAbertura = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DataFinalizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chamado", x => x.ChamadoId);
                });

            migrationBuilder.CreateTable(
                name: "ItemChamado",
                schema: "dbo",
                columns: table => new
                {
                    ItemChamadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChamadoId = table.Column<int>(type: "int", nullable: false),
                    EquipamentoId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemChamado", x => x.ItemChamadoId);
                    table.ForeignKey(
                        name: "FK_ItemChamado_Chamado_ChamadoId",
                        column: x => x.ChamadoId,
                        principalSchema: "dbo",
                        principalTable: "Chamado",
                        principalColumn: "ChamadoId",
                        onDelete: ReferentialAction.Cascade);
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
                    table.ForeignKey(
                        name: "FK_FaturamentoItemChamado_ItemChamado_ItemChamadoId",
                        column: x => x.ItemChamadoId,
                        principalSchema: "dbo",
                        principalTable: "ItemChamado",
                        principalColumn: "ItemChamadoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_FaturamentoItemChamado_Item",
                schema: "dbo",
                table: "FaturamentoItemChamado",
                column: "ItemChamadoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemChamado_ChamadoId",
                schema: "dbo",
                table: "ItemChamado",
                column: "ChamadoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FaturamentoItemChamado",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ItemChamado",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Chamado",
                schema: "dbo");
        }
    }
}
