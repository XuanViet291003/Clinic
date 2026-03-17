namespace ClinicBE.Core.DTOs.Entities.MedicalRecord
{
    public class MedicalRecordGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid ConsultationMeetingId { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
