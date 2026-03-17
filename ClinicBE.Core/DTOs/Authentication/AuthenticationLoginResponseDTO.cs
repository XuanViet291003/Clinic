namespace ClinicBE.Core.DTOs.Authentication
{
    public class AuthenticationLoginResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime? ExpiresOn { get; set; }
        public string RedirectUrl { get; set; } = string.Empty;
        public Guid? UserId { get; set; } = Guid.Empty;
    }
}
