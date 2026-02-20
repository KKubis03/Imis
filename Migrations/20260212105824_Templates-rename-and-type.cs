using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Imis.Migrations
{
    /// <inheritdoc />
    public partial class Templatesrenameandtype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Docs_Templates",
                newName: "Templates"
            );

            migrationBuilder.AddColumn<string>(
            name: "Type",
            table: "Templates",
            type: "nvarchar(50)",
            nullable: false,
            defaultValue: "DOCUMENT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Templates"
            );

            migrationBuilder.RenameTable(
                name: "Docs_Templates",
                newName: "Templates"
            );
        }
    }
}
