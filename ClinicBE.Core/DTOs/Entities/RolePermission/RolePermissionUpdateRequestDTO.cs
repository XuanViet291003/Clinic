namespace ClinicBE.Core.DTOs.Entities.RolePermission
{
    public class RolePermissionUpdateRequestDTO
    {
        public Guid Id { get; set; }

        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }
    }
}
