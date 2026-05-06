using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniRent.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantAndFeedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "RentalRecords",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "RentalInquiries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PropertyFeedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyFeedbacks_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyFeedbacks_Users_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RentalRecords_TenantId",
                table: "RentalRecords",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalInquiries_TenantId",
                table: "RentalInquiries",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeedbacks_PropertyId",
                table: "PropertyFeedbacks",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeedbacks_TenantId",
                table: "PropertyFeedbacks",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_RentalInquiries_Users_TenantId",
                table: "RentalInquiries",
                column: "TenantId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRecords_Users_TenantId",
                table: "RentalRecords",
                column: "TenantId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalInquiries_Users_TenantId",
                table: "RentalInquiries");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalRecords_Users_TenantId",
                table: "RentalRecords");

            migrationBuilder.DropTable(
                name: "PropertyFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_RentalRecords_TenantId",
                table: "RentalRecords");

            migrationBuilder.DropIndex(
                name: "IX_RentalInquiries_TenantId",
                table: "RentalInquiries");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "RentalRecords");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "RentalInquiries");
        }
    }
}
