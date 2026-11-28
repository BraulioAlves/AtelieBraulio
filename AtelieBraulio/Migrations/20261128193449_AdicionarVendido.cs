using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtelieBraulio.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarVendido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CidadeVenda",
                table: "Quadros",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Vendido",
                table: "Quadros",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CidadeVenda",
                table: "Quadros");

            migrationBuilder.DropColumn(
                name: "Vendido",
                table: "Quadros");
        }
    }
}
