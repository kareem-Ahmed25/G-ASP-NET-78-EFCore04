using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore04.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "Corniche Road, Smouha, Alexandria", "Alexandria Branch", "0345430000" },
                    { "CAI-01", "26 July Street, Downtown, Cairo", "Cairo Main Branch", "0225780000" },
                    { "GIZ-01", "Tahrir Street, Dokki, Giza", "Giza Branch", "0233370000" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "CAI-01", "khaled.mansour@nationalbank.com", "Khaled Mansour", new DateTime(2018, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01012345678" },
                    { 2, "ALX-01", "salma.hassan@nationalbank.com", "Salma Hassan", new DateTime(2020, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01123456789" },
                    { 3, "GIZ-01", "omar.fathy@nationalbank.com", "Omar Fathy", new DateTime(2021, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "01234567890" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");
        }
    }
}
