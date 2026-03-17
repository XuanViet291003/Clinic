using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateData_1638_20260316 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "ParentId", "SyncWithRole" },
                values: new object[,]
                {
                    { new Guid("5a6b7c8d-9e0f-4a1b-8c2d-3e4f5a6b7c8d"), "PatientListDoctor", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Danh sách bệnh nhân", null, true },
                    { new Guid("6b7c8d9e-0f1a-4b2c-8d3e-4f5a6b7c8d9e"), "PrescriptionListPatient", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Đơn thuốc của tôi", null, true }
                });

            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("e5f6a7b8-c9d0-4e1f-8a2b-3c4d5e6f7a8b"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("5a6b7c8d-9e0f-4a1b-8c2d-3e4f5a6b7c8d"), new Guid("d9e2f3a4-5b6c-4d7e-8f9a-0b1c2d3e4f5a") },
                    { new Guid("f7a8b9c0-d1e2-4f3a-8b4c-5d6e7f8a9b0c"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("6b7c8d9e-0f1a-4b2c-8d3e-4f5a6b7c8d9e"), new Guid("e1f2a3b4-c5d6-4e7f-8a9b-1c2d3e4f5a6b") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("e5f6a7b8-c9d0-4e1f-8a2b-3c4d5e6f7a8b"));

            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("f7a8b9c0-d1e2-4f3a-8b4c-5d6e7f8a9b0c"));

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("5a6b7c8d-9e0f-4a1b-8c2d-3e4f5a6b7c8d"));

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("6b7c8d9e-0f1a-4b2c-8d3e-4f5a6b7c8d9e"));
        }
    }
}
