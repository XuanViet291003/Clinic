namespace ClinicBE.Core.DTOs.Entities.RolePermission
{
    public class RolePermissionCreateRequestDTO
    {
        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }
    }
}
