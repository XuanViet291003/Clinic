using ClinicBE.BUS.Services;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories;
using ClinicBE.DAL.Repositories.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.API.Configurations
{
    public static class DIConfiguration
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ClinicDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            //Util services
            services.AddScoped<UnitOfWork>();
            //Repos
            services.AddScoped<ConsultationMeetingRepository>();
            services.AddScoped<PaymentTransactionRepository>();
            services.AddScoped<ConsultationMeetingTypeRepository>();
            services.AddScoped<ConsultationRepository>();
            services.AddScoped<InvoiceDetailRepository>();
            services.AddScoped<InvoiceRepository>();
            services.AddScoped<MedicalRecordDetailRepository>();
            services.AddScoped<MedicalRecordEntryTypeRepository>();
            services.AddScoped<MedicalRecordRepository>();
            services.AddScoped<MedicineRepository>();
            services.AddScoped<PermissionRepository>();
            services.AddScoped<PrescriptionMedicineRepository>();
            services.AddScoped<PrescriptionRepository>();
            services.AddScoped<RolePermissionRepository>();
            services.AddScoped<RoleRepository>();
            services.AddScoped<SystemConfigRepository>();
            services.AddScoped<UserPermissionRepository>();
            services.AddScoped<UserRepository>();
            services.AddScoped<UserRoleRepository>();
            services.AddScoped<UserSessionRepository>();
            //Services
            services.AddScoped<AuthenticationService>();
            services.AddScoped<DigitalPaymentService>();
            //
            services.AddScoped<ConsultationMeetingService>();
            services.AddScoped<ConsultationMeetingTypeService>();
            services.AddScoped<ConsultationService>();
            services.AddScoped<InvoiceDetailService>();
            services.AddScoped<InvoiceService>();
            services.AddScoped<MedicalRecordEntryTypeService>();
            services.AddScoped<MedicalRecordService>();
            services.AddScoped<MedicineService>();
            services.AddScoped<PermissionService>();
            services.AddScoped<PrescriptionMedicineService>();
            services.AddScoped<PrescriptionService>();
            services.AddScoped<RolePermissionService>();
            services.AddScoped<RoleService>();
            services.AddScoped<SystemConfigService>();
            services.AddScoped<UserService>();
            services.AddScoped<UserSessionService>();

            return services;
        }
    }
}
