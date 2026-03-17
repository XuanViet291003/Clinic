using ClinicBE.Core.DTOs.Entities.Role;

namespace ClinicBE.Core.DTOs.Entities.User
{
    public class UserGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string HealthInsuranceNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public List<RoleGetByIdResponseDTO> Roles { get; set; } = new List<RoleGetByIdResponseDTO>();
    }
}
