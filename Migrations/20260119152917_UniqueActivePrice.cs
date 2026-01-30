using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Imis.Migrations
{
    /// <inheritdoc />
    public partial class UniqueActivePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PriceList_AppointmentTypeId",
                table: "PriceList");

            migrationBuilder.CreateIndex(
                name: "IX_PriceList_AppointmentTypeId",
                table: "PriceList",
                column: "AppointmentTypeId",
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PriceList_AppointmentTypeId",
                table: "PriceList");

            migrationBuilder.CreateIndex(
                name: "IX_PriceList_AppointmentTypeId",
                table: "PriceList",
                column: "AppointmentTypeId");
        }
    }
}
