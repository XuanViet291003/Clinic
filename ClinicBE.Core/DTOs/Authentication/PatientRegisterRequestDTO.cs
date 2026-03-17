namespace ClinicBE.Core.DTOs.Authentication
{
    public class PatientRegisterRequestDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}

