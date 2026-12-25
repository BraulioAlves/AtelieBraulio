using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtelieBraulio.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Categoria",
                table: "Quadros",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Categoria",
                table: "Quadros");
        }
    }
}
