using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoDigital.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AGENCIAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NUMERO = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    NOME = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    ENDERECO = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AGENCIAS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PRODUTOS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    DESCRICAO = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: false),
                    ATIVO = table.Column<int>(type: "NUMBER(1)", nullable: false),
                    TIPO_PRODUTO = table.Column<string>(type: "NVARCHAR2(21)", maxLength: 21, nullable: false),
                    TAXA_JUROS_MENSAL = table.Column<decimal>(type: "DECIMAL(6,4)", precision: 6, scale: 4, nullable: true),
                    PRAZO_MAX_MESES = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    LIMITE_MAXIMO = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true),
                    MDR_DEBITO = table.Column<decimal>(type: "DECIMAL(6,4)", precision: 6, scale: 4, nullable: true),
                    MDR_CREDITO = table.Column<decimal>(type: "DECIMAL(6,4)", precision: 6, scale: 4, nullable: true),
                    ALUGUEL_MENSAL = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true),
                    CNPJ_EMPREGADORA = table.Column<string>(type: "NVARCHAR2(18)", maxLength: 18, nullable: true),
                    SALARIO_BRUTO = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUTOS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CLIENTES",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    TELEFONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    CRIADO_EM = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    AGENCIA_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    TIPO_CLIENTE = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: false),
                    CPF = table.Column<string>(type: "NVARCHAR2(14)", maxLength: 14, nullable: true),
                    DATA_NASCIMENTO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    RENDA_MENSAL = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true),
                    CNPJ = table.Column<string>(type: "NVARCHAR2(18)", maxLength: 18, nullable: true),
                    RAZAO_SOCIAL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    FATURAMENTO_MENSAL = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLIENTES_AGENCIAS_AGENCIA_ID",
                        column: x => x.AGENCIA_ID,
                        principalTable: "AGENCIAS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CONTRATACOES",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    CLIENTE_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    PRODUTO_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    VALOR_SOLICITADO = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    PRAZO_MESES = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    STATUS = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MENSAGEM = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    SCORE_CALCULADO = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    TAXA_APLICADA = table.Column<decimal>(type: "DECIMAL(6,4)", precision: 6, scale: 4, nullable: true),
                    SOLICITADA_EM = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PROCESSADA_EM = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTRATACOES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CONTRATACOES_CLIENTES_CLIENTE_ID",
                        column: x => x.CLIENTE_ID,
                        principalTable: "CLIENTES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONTRATACOES_PRODUTOS_PRODUTO_ID",
                        column: x => x.PRODUTO_ID,
                        principalTable: "PRODUTOS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AGENCIAS_NUMERO",
                table: "AGENCIAS",
                column: "NUMERO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTES_AGENCIA_ID",
                table: "CLIENTES",
                column: "AGENCIA_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTES_CNPJ",
                table: "CLIENTES",
                column: "CNPJ",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CLIENTES_CPF",
                table: "CLIENTES",
                column: "CPF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CONTRATACOES_CLIENTE_ID",
                table: "CONTRATACOES",
                column: "CLIENTE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CONTRATACOES_PRODUTO_ID",
                table: "CONTRATACOES",
                column: "PRODUTO_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CONTRATACOES");

            migrationBuilder.DropTable(
                name: "CLIENTES");

            migrationBuilder.DropTable(
                name: "PRODUTOS");

            migrationBuilder.DropTable(
                name: "AGENCIAS");
        }
    }
}
