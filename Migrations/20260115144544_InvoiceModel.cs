using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Imis.Migrations
{
    /// <inheritdoc />
    public partial class InvoiceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "Invoices",
                newName: "FinalAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "BaseAmount",
                table: "Invoices",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);
            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "Invoices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseAmount",
                table: "Invoices");

            migrationBuilder.RenameColumn(
                name: "FinalAmount",
                table: "Invoices",
                newName: "TotalAmount");
        }
    }
}
