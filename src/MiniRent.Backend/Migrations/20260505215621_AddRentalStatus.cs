using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniRent.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RentalRecords");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RentalRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "RentalRecords");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RentalRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
