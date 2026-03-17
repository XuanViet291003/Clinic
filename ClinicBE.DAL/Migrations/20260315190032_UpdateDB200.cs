using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB200 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "ParentId", "SyncWithRole" },
                values: new object[] { new Guid("f2b3c4d5-e6f7-48a9-91b2-2c3d4e5f6a71"), "MedicalRecordList", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Quản lý bệnh án", null, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("f2b3c4d5-e6f7-48a9-91b2-2c3d4e5f6a71"));
        }
    }
}
