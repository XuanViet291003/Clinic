using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB213 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "ParentId", "SyncWithRole" },
                values: new object[] { new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"), "PatientList", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Danh sách bệnh nhân", null, true });

            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("b3c4d5e6-f7a8-4b9c-8d1e-2f3a4b5c6d72"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"), new Guid("c8f1e2d3-4b5a-4c6d-8e7f-1a2b3c4d5e6f") },
                    { new Guid("c4d5e6f7-a8b9-4c1d-2e3f-4a5b6c7d8e93"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"), new Guid("f2a3b4c5-d6e7-4f8a-9b0c-1d2e3f4a5b6c") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("b3c4d5e6-f7a8-4b9c-8d1e-2f3a4b5c6d72"));

            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("c4d5e6f7-a8b9-4c1d-2e3f-4a5b6c7d8e93"));

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"));
        }
    }
}
