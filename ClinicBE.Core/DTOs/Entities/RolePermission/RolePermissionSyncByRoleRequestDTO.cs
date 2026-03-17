namespace ClinicBE.Core.DTOs.Entities.RolePermission
{
    public class RolePermissionSyncByRoleRequestDTO
    {
        public Guid RoleId { get; set; }
        public List<Guid> PermissionIds { get; set; } = new List<Guid>();
    }
}
