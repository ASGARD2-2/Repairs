using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repairs.Migrations
{
    /// <inheritdoc />
    public partial class UniqueDeviceReceivedOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Repairs_DeviceName_ReceivedOn",
                table: "Repairs",
                columns: new[] { "DeviceName", "ReceivedOn" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Repairs_DeviceName_ReceivedOn",
                table: "Repairs");
        }
    }
}
