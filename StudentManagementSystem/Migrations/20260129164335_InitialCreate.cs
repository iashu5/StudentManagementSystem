using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Course = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Course", "CreatedAt", "DateOfBirth", "Email", "MobileNumber", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Computer Science", new DateTime(2026, 1, 29, 16, 43, 34, 918, DateTimeKind.Utc).AddTicks(7545), new DateTime(2000, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "john.smith@example.com", "1234567890", "John Smith", null },
                    { 2, "Business Administration", new DateTime(2026, 1, 29, 16, 43, 34, 918, DateTimeKind.Utc).AddTicks(7564), new DateTime(1999, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.j@example.com", "0987654321", "Sarah Johnson", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
