namespace ClinicBE.Core.DTOs.Entities.Permission
{
    public class PermissionCreateRequestDTO
    {
        public Guid? ParentId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool SyncWithRole { get; set; }
    }
}
