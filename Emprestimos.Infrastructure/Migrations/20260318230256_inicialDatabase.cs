using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Emprestimos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class inicialDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Emprestimos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Emprestimos");
        }
    }
}
