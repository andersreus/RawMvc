using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RawMvc.Core.Migrations
{
    /// <inheritdoc />
    public partial class ReplacedIdWithIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PokeDexId",
                table: "Pokemon",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PokeDexId",
                table: "Pokemon");
        }
    }
}
