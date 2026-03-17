using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicBE.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateData_1558_20260316 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"));

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "ConsultationMeeting");

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "InvoiceDetail",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PaymentTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentGateway = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_Invoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "ParentId", "SyncWithRole" },
                values: new object[,]
                {
                    { new Guid("4b5c6d7e-8f9a-4b1c-9d2e-3f4a5b6c7d8e"), "InvoiceListPatient", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Hóa đơn của tôi", null, true },
                    { new Guid("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d"), "MedicalRecordListPatient", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Bệnh án của tôi", null, true }
                });

            migrationBuilder.InsertData(
                table: "SystemConfig",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "Description", "IsDeleted", "Name", "ParentId", "Value" },
                values: new object[,]
                {
                    { new Guid("a7b8c9d0-1e2f-4a3b-5c6d-7e8f9a0b1c2d"), "EMAIL_USER_REGISTER_SUCCESS_CONTENT", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nội dung email gửi cho người dùng khi đăng ký thành công", false, "Nội dung email: Đăng ký tài khoản thành công cho người dùng", null, "<p>Xin chào {UserName},</p><p>Bạn đã đăng ký tài khoản thành công trên hệ thống.</p>" },
                    { new Guid("b2e1c7a2-4e3b-4c8a-9f1d-2e3c4b5a6d7e"), "EMAIL_DOCTOR_CONSULTATION_APPROVED_TITLE", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Tiêu đề email gửi cho bác sĩ khi có lịch khám mới được duyệt", false, "Tiêu đề email: Lịch khám được duyệt cho bác sĩ", null, "Lịch khám mới đã được duyệt: {ConsultationTitle}" },
                    { new Guid("c3f2d8b4-5f6a-4b7c-8d9e-0f1a2b3c4d5e"), "EMAIL_DOCTOR_CONSULTATION_APPROVED_CONTENT", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nội dung email gửi cho bác sĩ khi có lịch khám mới được duyệt", false, "Nội dung email: Lịch khám được duyệt cho bác sĩ", null, "<p>Xin chào Bác sĩ {DoctorName},</p><p>Lịch khám <b>{ConsultationTitle}</b> đã được duyệt và sẽ diễn ra vào <b>{FromDate}</b>.</p>" },
                    { new Guid("d4a3e9c5-6b7d-4e8f-9a0b-1c2d3e4f5a6b"), "EMAIL_ADMIN_CONSULTATION_PENDING_TITLE", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Tiêu đề email gửi cho admin khi có lịch khám mới chờ duyệt", false, "Tiêu đề email: Lịch khám mới chờ duyệt cho admin", null, "Lịch khám mới chờ duyệt: {ConsultationTitle}" },
                    { new Guid("e5b4f1d6-7c8e-4f9a-0b1c-2d3e4f5a6b7c"), "EMAIL_ADMIN_CONSULTATION_PENDING_CONTENT", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nội dung email gửi cho admin khi có lịch khám mới chờ duyệt", false, "Nội dung email: Lịch khám mới chờ duyệt cho admin", null, "<p>Xin chào Quản trị viên,</p><p>Lịch khám <b>{ConsultationTitle}</b> vừa được tạo và đang chờ duyệt.</p>" },
                    { new Guid("f6c5a2b7-8d9e-4f0a-1b2c-3d4e5f6a7b8c"), "EMAIL_USER_REGISTER_SUCCESS_TITLE", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Tiêu đề email gửi cho người dùng khi đăng ký thành công", false, "Tiêu đề email: Đăng ký tài khoản thành công cho người dùng", null, "Đăng ký tài khoản thành công" }
                });

            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "PermissionId", "RoleId" },
                values: new object[] { new Guid("5e6f7a8b-9c0d-4e1f-8a2b-3c4d5e6f7a8b"), new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, new Guid("4b5c6d7e-8f9a-4b1c-9d2e-3f4a5b6c7d8e"), new Guid("e1f2a3b4-c5d6-4e7f-8a9b-1c2d3e4f5a6b") });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_InvoiceId",
                table: "PaymentTransactions",
                column: "InvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentTransactions");

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d"));

            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: new Guid("5e6f7a8b-9c0d-4e1f-8a2b-3c4d5e6f7a8b"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("a7b8c9d0-1e2f-4a3b-5c6d-7e8f9a0b1c2d"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("b2e1c7a2-4e3b-4c8a-9f1d-2e3c4b5a6d7e"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("c3f2d8b4-5f6a-4b7c-8d9e-0f1a2b3c4d5e"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("d4a3e9c5-6b7d-4e8f-9a0b-1c2d3e4f5a6b"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("e5b4f1d6-7c8e-4f9a-0b1c-2d3e4f5a6b7c"));

            migrationBuilder.DeleteData(
                table: "SystemConfig",
                keyColumn: "Id",
                keyValue: new Guid("f6c5a2b7-8d9e-4f0a-1b2c-3d4e5f6a7b8c"));

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: new Guid("4b5c6d7e-8f9a-4b1c-9d2e-3f4a5b6c7d8e"));

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "InvoiceDetail");

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "ConsultationMeeting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedOn", "DeletedBy", "DeletedOn", "IsDeleted", "Name", "ParentId", "SyncWithRole" },
                values: new object[] { new Guid("a3b4c5d6-e7f8-49a1-92b3-3c4d5e6f7a81"), "PatientList", new Guid("b7e2c1a2-3f4d-4e8a-9c1b-2d3e4f5a6b7c"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "Danh sách bệnh nhân", null, true });
        }
    }
}
