using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repairs.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceNameSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeviceNameSearch",
                table: "Repairs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            // для записів, що вже є
            migrationBuilder.Sql("UPDATE Repairs SET DeviceNameSearch = lower(DeviceName)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceNameSearch",
                table: "Repairs");
        }
    }
}
