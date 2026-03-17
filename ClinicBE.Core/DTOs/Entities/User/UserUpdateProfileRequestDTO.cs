using System;

namespace ClinicBE.Core.DTOs.Entities.User
{
    public class UserUpdateProfileRequestDTO
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string HealthInsuranceNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
