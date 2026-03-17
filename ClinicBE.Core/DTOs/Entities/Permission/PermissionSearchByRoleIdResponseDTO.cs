namespace ClinicBE.Core.DTOs.Entities.Permission
{
    public class PermissionSearchByRoleIdResponseDTO
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool SyncWithRole { get; set; }

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public Guid? RolePermissionId { get; set; }
    }
}
