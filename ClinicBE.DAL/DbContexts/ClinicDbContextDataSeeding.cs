using ClinicBE.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace ClinicBE.DAL.DbContexts
{
    internal class ClinicDbContextDataSeeding
    {
        ModelBuilder _modelBuilder;
        public ClinicDbContextDataSeeding(ModelBuilder modelBuilder)
        {
            _modelBuilder = modelBuilder;
        }

        public void SeedData()
        {
            #region User
            _modelBuilder.Entity<User>().HasData(new User()
            {
                Id = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                FullName = "Quản trị hệ thống",
                Account = "admin",
                Password = "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92",
                Email = "admin@clinic.com",
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            #endregion

            #region Role
            _modelBuilder.Entity<Role>().HasData(new Role()
            {
                Id = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"),
                Code = "Admin",
                Name = "Quản trị viên",
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Role>().HasData(new Role()
            {
                Id = Guid.Parse("D9E2F3A4-5B6C-4D7E-8F9A-0B1C2D3E4F5A"),
                Code = "Doctor",
                Name = "Bác sĩ",
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Role>().HasData(new Role()
            {
                Id = Guid.Parse("E1F2A3B4-C5D6-4E7F-8A9B-1C2D3E4F5A6B"),
                Code = "Patient",
                Name = "Bệnh nhân",
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Role>().HasData(new Role()
            {
                Id = Guid.Parse("F2A3B4C5-D6E7-4F8A-9B0C-1D2E3F4A5B6C"),
                Code = "Receptionist",
                Name = "Lễ tân",
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            #endregion

            #region UserRole
            _modelBuilder.Entity<UserRole>().HasData(new UserRole()
            {
                Id = Guid.Parse("A3B2C1D4-E5F6-4A7B-8C9D-0E1F2A3B4C5D"),
                UserId = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"),
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            #endregion

            #region Medicine
            _modelBuilder.Entity<Medicine>().HasData(
                new Medicine { Id = Guid.Parse("B1C2D3E4-F5A6-4B7C-8D9E-0F1A2B3C4D5E"), Code = "PARA", Name = "Paracetamol", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false },
                new Medicine { Id = Guid.Parse("C2D3E4F5-A6B7-4C8D-9E0F-1A2B3C4D5E6F"), Code = "AMOX", Name = "Amoxicillin", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false },
                new Medicine { Id = Guid.Parse("D3E4F5A6-B7C8-4D9E-0F1A-2B3C4D5E6F7A"), Code = "IBUP", Name = "Ibuprofen", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false }
            );
            #endregion

            #region ConsultationMeetingType
            _modelBuilder.Entity<ConsultationMeetingType>().HasData(
                new ConsultationMeetingType { Id = Guid.Parse("E4F5A6B7-C8D9-4E0F-1A2B-3C4D5E6F7A8B"), Code = "GENERAL", Name = "Khám tổng quát", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false },
                new ConsultationMeetingType { Id = Guid.Parse("F5A6B7C8-D9E0-4F1A-2B3C-4D5E6F7A8B9C"), Code = "SPECIALIST", Name = "Khám chuyên khoa", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false }
            );
            #endregion

            #region MedicalRecordEntryType
            _modelBuilder.Entity<MedicalRecordEntryType>().HasData(
                new MedicalRecordEntryType { Id = Guid.Parse("A6B7C8D9-E0F1-4A2B-3C4D-5E6F7A8B9C0D"), Code = "HEIGHT", Name = "Chiều cao", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false },
                new MedicalRecordEntryType { Id = Guid.Parse("B7C8D9E0-F1A2-4B3C-4D5E-6F7A8B9C0D1E"), Code = "WEIGHT", Name = "Cân nặng", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false },
                new MedicalRecordEntryType { Id = Guid.Parse("C8D9E0F1-A2B3-4C4D-5E6F-7A8B9C0D1E2F"), Code = "TEMP", Name = "Nhiệt độ cơ thể", CreatedOn = new DateTime(2026, 1, 1), CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"), IsDeleted = false }
            );
            #endregion

            #region Permission
            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("5A6B7C8D-9E0F-4A1B-8C2D-3E4F5A6B7C8D"),
                Code = "PatientListDoctor",
                Name = "Danh sách bệnh nhân",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("6B7C8D9E-0F1A-4B2C-8D3E-4F5A6B7C8D9E"),
                Code = "PrescriptionListPatient",
                Name = "Đơn thuốc của tôi",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            
            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("F1A2B3C4-D5E6-47F8-90A1-1B2C3D4E5F60"),
                Code = "UserList",
                Name = "Quản lý người dùng",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("A1B2C3D4-E5F6-47A8-90B1-2C3D4E5F6A70"),
                Code = "RoleList",
                Name = "Quản lý vai trò",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("B1C2D3E4-F5A6-47B8-90C1-3D4E5F6A7B80"),
                Code = "PermissionList",
                Name = "Quản lý quyền",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()             {
                Id = Guid.Parse("C1D2E3F4-A5B6-47C8-90D1-4E5F6A7B8C90"),
                Code = "MedicalRecordEntryTypeList",
                Name = "Quản lý loại chỉ số hồ sơ",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("D1E2F3A4-B5C6-47D8-90E1-5F6A7B8C9D01"),
                Code = "MedicineList",
                Name = "Quản lý thuốc",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("E1F2A3B4-C5D6-47E8-90F1-6A7B8C9D0E12"),
                Code = "ConsultationList",
                Name = "Quản lý lịch khám",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("F1E2D3C4-B5A6-47F8-9011-7A8B9C0D1E23"),
                Code = "ConsultationMeetingTypeList",
                Name = "Quản lý loại lịch khám",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("1A2B3C4D-5E6F-4718-9021-8A9B0C1D2E34"),
                Code = "InvoiceList",
                Name = "Quản lý hóa đơn",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("2A3B4C5D-6E7F-4728-9031-9A0B1C2D3E45"),
                Code = "ConsultationMeetingListPatient",
                Name = "Lịch khám của tôi (Bệnh nhân)",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("3A4B5C6D-7E8F-4738-9041-AB0C1D2E3F56"),
                Code = "ConsultationMeetingListDoctor",
                Name = "Lịch khám của tôi (Bác sĩ)",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("F2B3C4D5-E6F7-48A9-91B2-2C3D4E5F6A71"),
                Code = "MedicalRecordList",
                Name = "Quản lý bệnh án",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("A1B2C3D4-E5F6-4A7B-8C9D-0E1F2A3B4C5D"),
                Code = "MedicalRecordListPatient",
                Name = "Bệnh án của tôi",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<Permission>().HasData(new Permission()
            {
                Id = Guid.Parse("4B5C6D7E-8F9A-4B1C-9D2E-3F4A5B6C7D8E"),
                Code = "InvoiceListPatient",
                Name = "Hóa đơn của tôi",
                SyncWithRole = true,
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            #endregion

            #region RolePermission
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("E5F6A7B8-C9D0-4E1F-8A2B-3C4D5E6F7A8B"),
                RoleId = Guid.Parse("D9E2F3A4-5B6C-4D7E-8F9A-0B1C2D3E4F5A"), // Doctor
                PermissionId = Guid.Parse("5A6B7C8D-9E0F-4A1B-8C2D-3E4F5A6B7C8D"), // PatientListDoctor
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });

            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("F7A8B9C0-D1E2-4F3A-8B4C-5D6E7F8A9B0C"),
                RoleId = Guid.Parse("E1F2A3B4-C5D6-4E7F-8A9B-1C2D3E4F5A6B"), // Patient
                PermissionId = Guid.Parse("6B7C8D9E-0F1A-4B2C-8D3E-4F5A6B7C8D9E"), // PrescriptionListPatient
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("B31CA923-DDFF-4314-A15D-0D6D6329412D"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("F1A2B3C4-D5E6-47F8-90A1-1B2C3D4E5F60"), // UserList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("3CEF3526-15F8-4C5B-9911-03FDF6ECBE0C"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("A1B2C3D4-E5F6-47A8-90B1-2C3D4E5F6A70"), // RoleList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("2FFC6F33-73F0-4038-949E-9EF56364196B"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("B1C2D3E4-F5A6-47B8-90C1-3D4E5F6A7B80"), // PermissionList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("571465F3-19B7-414B-9071-CD425F47B1AC"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("C1D2E3F4-A5B6-47C8-90D1-4E5F6A7B8C90"), // MedicalRecordEntryTypeList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("7C261976-F167-4BD6-9E86-25FA1603B5AC"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("D1E2F3A4-B5C6-47D8-90E1-5F6A7B8C9D01"), // MedicineList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("1590BD5D-CE5A-487F-8FA9-F21632136F2E"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("E1F2A3B4-C5D6-47E8-90F1-6A7B8C9D0E12"), // ConsultationList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("F66EE41E-B56C-4A47-BC13-D9A5EF5CF677"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("F1E2D3C4-B5A6-47F8-9011-7A8B9C0D1E23"), // ConsultationMeetingTypeList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("51CAF864-9DF5-48C0-A6FB-C8B5591C6628"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("1A2B3C4D-5E6F-4718-9021-8A9B0C1D2E34"), // InvoiceList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("A9B8C7D6-E5F4-4A3B-9C2D-1E0F1A2B3C4D"),
                RoleId = Guid.Parse("E1F2A3B4-C5D6-4E7F-8A9B-1C2D3E4F5A6B"), // Patient
                PermissionId = Guid.Parse("2A3B4C5D-6E7F-4728-9031-9A0B1C2D3E45"), // ConsultationMeetingListPatient
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("B8C7D6E5-F4A3-4B2C-9D1E-0F1A2B3C4D5E"),
                RoleId = Guid.Parse("D9E2F3A4-5B6C-4D7E-8F9A-0B1C2D3E4F5A"), // Doctor
                PermissionId = Guid.Parse("3A4B5C6D-7E8F-4738-9041-AB0C1D2E3F56"), // ConsultationMeetingListDoctor
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("C2D3E4F5-A6B7-4C8D-9E0F-1A2B3C4D5E71"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("F2B3C4D5-E6F7-48A9-91B2-2C3D4E5F6A71"), // MedicalRecordList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("B3C4D5E6-F7A8-4B9C-8D1E-2F3A4B5C6D72"),
                RoleId = Guid.Parse("C8F1E2D3-4B5A-4C6D-8E7F-1A2B3C4D5E6F"), // Admin
                PermissionId = Guid.Parse("A3B4C5D6-E7F8-49A1-92B3-3C4D5E6F7A81"), // PatientList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("C4D5E6F7-A8B9-4C1D-2E3F-4A5B6C7D8E93"),
                RoleId = Guid.Parse("F2A3B4C5-D6E7-4F8A-9B0C-1D2E3F4A5B6C"), // Receptionist
                PermissionId = Guid.Parse("A3B4C5D6-E7F8-49A1-92B3-3C4D5E6F7A81"), // PatientList
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            _modelBuilder.Entity<RolePermission>().HasData(new RolePermission()
            {
                Id = Guid.Parse("5E6F7A8B-9C0D-4E1F-8A2B-3C4D5E6F7A8B"),
                RoleId = Guid.Parse("E1F2A3B4-C5D6-4E7F-8A9B-1C2D3E4F5A6B"), // Patient
                PermissionId = Guid.Parse("4B5C6D7E-8F9A-4B1C-9D2E-3F4A5B6C7D8E"), // InvoiceListPatient
                CreatedOn = new DateTime(2026, 1, 1),
                CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                IsDeleted = false
            });
            #endregion

            #region SystemConfig
            _modelBuilder.Entity<SystemConfig>().HasData(
                new SystemConfig
                {
                    Id = Guid.Parse("b2e1c7a2-4e3b-4c8a-9f1d-2e3c4b5a6d7e"),
                    Code = "EMAIL_DOCTOR_CONSULTATION_APPROVED_TITLE",
                    Name = "Tiêu đề email: Lịch khám được duyệt cho bác sĩ",
                    Description = "Tiêu đề email gửi cho bác sĩ khi có lịch khám mới được duyệt",
                    Value = "Lịch khám mới đã được duyệt: {ConsultationTitle}",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                },
                new SystemConfig
                {
                    Id = Guid.Parse("c3f2d8b4-5f6a-4b7c-8d9e-0f1a2b3c4d5e"),
                    Code = "EMAIL_DOCTOR_CONSULTATION_APPROVED_CONTENT",
                    Name = "Nội dung email: Lịch khám được duyệt cho bác sĩ",
                    Description = "Nội dung email gửi cho bác sĩ khi có lịch khám mới được duyệt",
                    Value = "<p>Xin chào Bác sĩ {DoctorName},</p><p>Lịch khám <b>{ConsultationTitle}</b> đã được duyệt và sẽ diễn ra vào <b>{FromDate}</b>.</p>",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                },
                new SystemConfig
                {
                    Id = Guid.Parse("d4a3e9c5-6b7d-4e8f-9a0b-1c2d3e4f5a6b"),
                    Code = "EMAIL_ADMIN_CONSULTATION_PENDING_TITLE",
                    Name = "Tiêu đề email: Lịch khám mới chờ duyệt cho admin",
                    Description = "Tiêu đề email gửi cho admin khi có lịch khám mới chờ duyệt",
                    Value = "Lịch khám mới chờ duyệt: {ConsultationTitle}",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                },
                new SystemConfig
                {
                    Id = Guid.Parse("e5b4f1d6-7c8e-4f9a-0b1c-2d3e4f5a6b7c"),
                    Code = "EMAIL_ADMIN_CONSULTATION_PENDING_CONTENT",
                    Name = "Nội dung email: Lịch khám mới chờ duyệt cho admin",
                    Description = "Nội dung email gửi cho admin khi có lịch khám mới chờ duyệt",
                    Value = "<p>Xin chào Quản trị viên,</p><p>Lịch khám <b>{ConsultationTitle}</b> vừa được tạo và đang chờ duyệt.</p>",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                },
                new SystemConfig
                {
                    Id = Guid.Parse("f6c5a2b7-8d9e-4f0a-1b2c-3d4e5f6a7b8c"),
                    Code = "EMAIL_USER_REGISTER_SUCCESS_TITLE",
                    Name = "Tiêu đề email: Đăng ký tài khoản thành công cho người dùng",
                    Description = "Tiêu đề email gửi cho người dùng khi đăng ký thành công",
                    Value = "Đăng ký tài khoản thành công",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                },
                new SystemConfig
                {
                    Id = Guid.Parse("a7b8c9d0-1e2f-4a3b-5c6d-7e8f9a0b1c2d"),
                    Code = "EMAIL_USER_REGISTER_SUCCESS_CONTENT",
                    Name = "Nội dung email: Đăng ký tài khoản thành công cho người dùng",
                    Description = "Nội dung email gửi cho người dùng khi đăng ký thành công",
                    Value = "<p>Xin chào {UserName},</p><p>Bạn đã đăng ký tài khoản thành công trên hệ thống.</p>",
                    CreatedOn = new DateTime(2026, 1, 1),
                    CreatedBy = Guid.Parse("B7E2C1A2-3F4D-4E8A-9C1B-2D3E4F5A6B7C"),
                    IsDeleted = false
                }
            );
            #endregion
        }
    }
}
