using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repairs.Migrations
{
    /// <inheritdoc />
    public partial class AddReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeviceTypeId",
                table: "Repairs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ServiceTypeId",
                table: "Repairs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "DeviceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Repairs_DeviceTypeId",
                table: "Repairs",
                column: "DeviceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Repairs_ServiceTypeId",
                table: "Repairs",
                column: "ServiceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Repairs_DeviceTypes_DeviceTypeId",
                table: "Repairs",
                column: "DeviceTypeId",
                principalTable: "DeviceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Repairs_ServiceTypes_ServiceTypeId",
                table: "Repairs",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Repairs_DeviceTypes_DeviceTypeId",
                table: "Repairs");

            migrationBuilder.DropForeignKey(
                name: "FK_Repairs_ServiceTypes_ServiceTypeId",
                table: "Repairs");

            migrationBuilder.DropTable(
                name: "DeviceTypes");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropIndex(
                name: "IX_Repairs_DeviceTypeId",
                table: "Repairs");

            migrationBuilder.DropIndex(
                name: "IX_Repairs_ServiceTypeId",
                table: "Repairs");

            migrationBuilder.DropColumn(
                name: "DeviceTypeId",
                table: "Repairs");

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "Repairs");
        }
    }
}
