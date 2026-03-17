namespace ClinicBE.Core.DTOs.Entities.RolePermission
{
    public class RolePermissionGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public string RoleName { get; set; } = string.Empty;
        public string PermissionName { get; set; } = string.Empty;
    }
}
