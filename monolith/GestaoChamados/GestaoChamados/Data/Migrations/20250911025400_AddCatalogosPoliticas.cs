using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoChamados.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogosPoliticas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Equipamento",
                schema: "dbo",
                columns: table => new
                {
                    EquipamentoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipamento", x => x.EquipamentoId);
                });

            migrationBuilder.CreateTable(
                name: "Fornecedor",
                schema: "dbo",
                columns: table => new
                {
                    FornecedorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RazaoSocial = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fornecedor", x => x.FornecedorId);
                });

            migrationBuilder.CreateTable(
                name: "Servico",
                schema: "dbo",
                columns: table => new
                {
                    ServicoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servico", x => x.ServicoId);
                });

            migrationBuilder.CreateTable(
                name: "Sistema",
                schema: "dbo",
                columns: table => new
                {
                    SistemaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sistema", x => x.SistemaId);
                });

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
                    table.ForeignKey(
                        name: "FK_BonusMulta_Fornecedor_FornecedorId",
                        column: x => x.FornecedorId,
                        principalSchema: "dbo",
                        principalTable: "Fornecedor",
                        principalColumn: "FornecedorId",
                        onDelete: ReferentialAction.Restrict);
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
                    table.ForeignKey(
                        name: "FK_PrecoEquipamento_Equipamento_EquipamentoId",
                        column: x => x.EquipamentoId,
                        principalSchema: "dbo",
                        principalTable: "Equipamento",
                        principalColumn: "EquipamentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrecoEquipamento_Fornecedor_FornecedorId",
                        column: x => x.FornecedorId,
                        principalSchema: "dbo",
                        principalTable: "Fornecedor",
                        principalColumn: "FornecedorId",
                        onDelete: ReferentialAction.Restrict);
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
                    table.ForeignKey(
                        name: "FK_CoberturaContrato_Fornecedor_FornecedorId",
                        column: x => x.FornecedorId,
                        principalSchema: "dbo",
                        principalTable: "Fornecedor",
                        principalColumn: "FornecedorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoberturaContrato_Servico_ServicoId",
                        column: x => x.ServicoId,
                        principalSchema: "dbo",
                        principalTable: "Servico",
                        principalColumn: "ServicoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoberturaContrato_Sistema_SistemaId",
                        column: x => x.SistemaId,
                        principalSchema: "dbo",
                        principalTable: "Sistema",
                        principalColumn: "SistemaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_BonusMulta_Periodo",
                schema: "dbo",
                table: "BonusMulta",
                columns: new[] { "FornecedorId", "DataInicioPeriodo", "DataFimPeriodo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoberturaContrato_FornecedorId",
                schema: "dbo",
                table: "CoberturaContrato",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_CoberturaContrato_ServicoId",
                schema: "dbo",
                table: "CoberturaContrato",
                column: "ServicoId");

            migrationBuilder.CreateIndex(
                name: "UX_Cobertura_Ativa",
                schema: "dbo",
                table: "CoberturaContrato",
                columns: new[] { "SistemaId", "ServicoId", "FornecedorId" },
                unique: true,
                filter: "[Ativo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PrecoEquipamento_FornecedorId",
                schema: "dbo",
                table: "PrecoEquipamento",
                column: "FornecedorId");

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
                name: "PrecoEquipamento",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Servico",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Sistema",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Equipamento",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Fornecedor",
                schema: "dbo");
        }
    }
}
