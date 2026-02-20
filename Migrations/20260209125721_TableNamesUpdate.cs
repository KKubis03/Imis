using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Imis.Migrations
{
    /// <inheritdoc />
    public partial class TableNamesUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.RenameTable(
                name: "Appointments_Statuses",
                newName: "Appointment_Statuses");

            migrationBuilder.RenameTable(
                name: "Appointments_Details",
                newName: "Appointment_Details");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Appointment_Statuses",
                newName: "Appointments_Statuses");

            migrationBuilder.RenameTable(
                name: "Appointment_Details",
                newName: "Appointments_Details");
        }
    }
}
