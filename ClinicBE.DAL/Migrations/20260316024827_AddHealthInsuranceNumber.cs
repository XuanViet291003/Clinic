using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddHealthInsuranceNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HealthInsuranceNumber",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"),
                column: "HealthInsuranceNumber",
                value: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HealthInsuranceNumber",
                table: "User");
        }
    }
}
