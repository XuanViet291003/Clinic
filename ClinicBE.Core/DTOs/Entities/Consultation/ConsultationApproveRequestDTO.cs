namespace ClinicBE.Core.DTOs.Entities.Consultation
{
    public class ConsultationApproveRequestDTO
    {
        public Guid Id { get; set; }
        public bool IsApproved { get; set; }
    }
}
