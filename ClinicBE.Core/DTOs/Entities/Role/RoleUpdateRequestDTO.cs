namespace ClinicBE.Core.DTOs.Entities.Role
{
    public class RoleUpdateRequestDTO
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
