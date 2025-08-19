using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlugaAPI.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarAnoEmMotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locacoes_Entregadores_EntregadorId",
                table: "Locacoes");

            migrationBuilder.DropForeignKey(
                name: "FK_Locacoes_Motos_MotoId",
                table: "Locacoes");

            migrationBuilder.DropColumn(
                name: "Disponivel",
                table: "Motos");

            migrationBuilder.RenameColumn(
                name: "CnhCaminhoArquivo",
                table: "Entregadores",
                newName: "TipoCnh");

            migrationBuilder.AddColumn<int>(
                name: "Ano",
                table: "Motos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataPrevisaoTermino",
                table: "Locacoes",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Plano",
                table: "Locacoes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Cpf",
                table: "Entregadores",
                type: "varchar(14)",
                maxLength: 14,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataNascimento",
                table: "Entregadores",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ImagemCnh",
                table: "Entregadores",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "NumeroCnh",
                table: "Entregadores",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Locacoes_Entregadores_EntregadorId",
                table: "Locacoes",
                column: "EntregadorId",
                principalTable: "Entregadores",
                principalColumn: "Identificador",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locacoes_Motos_MotoId",
                table: "Locacoes",
                column: "MotoId",
                principalTable: "Motos",
                principalColumn: "Identificador",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locacoes_Entregadores_EntregadorId",
                table: "Locacoes");

            migrationBuilder.DropForeignKey(
                name: "FK_Locacoes_Motos_MotoId",
                table: "Locacoes");

            migrationBuilder.DropColumn(
                name: "Ano",
                table: "Motos");

            migrationBuilder.DropColumn(
                name: "DataPrevisaoTermino",
                table: "Locacoes");

            migrationBuilder.DropColumn(
                name: "Plano",
                table: "Locacoes");

            migrationBuilder.DropColumn(
                name: "DataNascimento",
                table: "Entregadores");

            migrationBuilder.DropColumn(
                name: "ImagemCnh",
                table: "Entregadores");

            migrationBuilder.DropColumn(
                name: "NumeroCnh",
                table: "Entregadores");

            migrationBuilder.RenameColumn(
                name: "TipoCnh",
                table: "Entregadores",
                newName: "CnhCaminhoArquivo");

            migrationBuilder.AddColumn<bool>(
                name: "Disponivel",
                table: "Motos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Cpf",
                table: "Entregadores",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(14)",
                oldMaxLength: 14)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Locacoes_Entregadores_EntregadorId",
                table: "Locacoes",
                column: "EntregadorId",
                principalTable: "Entregadores",
                principalColumn: "Identificador",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locacoes_Motos_MotoId",
                table: "Locacoes",
                column: "MotoId",
                principalTable: "Motos",
                principalColumn: "Identificador",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
