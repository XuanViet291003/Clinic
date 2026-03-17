using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB200_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId" },
                values: new object[] { new Guid("c2d3e4f5-a6b7-4c8d-9e0f-1a2b3c4d5e71"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("f2b3c4d5-e6f7-48a9-91b2-2c3d4e5f6a71"), new Guid("c8f1e2d3-4b5a-4c6d-8e7f-1a2b3c4d5e6f") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("c2d3e4f5-a6b7-4c8d-9e0f-1a2b3c4d5e71"));
        }
    }
}
