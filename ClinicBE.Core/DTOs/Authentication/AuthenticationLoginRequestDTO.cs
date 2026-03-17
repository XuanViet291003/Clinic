namespace ClinicBE.Core.DTOs.Authentication
{
    public class AuthenticationLoginRequestDTO
    {
        public string Account { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
