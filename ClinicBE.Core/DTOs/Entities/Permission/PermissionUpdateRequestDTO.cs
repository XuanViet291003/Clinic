namespace ClinicBE.Core.DTOs.Entities.Permission
{
    public class PermissionUpdateRequestDTO
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool SyncWithRole { get; set; }
    }
}
