namespace ClinicBE.Core.DTOs.Entities.MedicalRecord
{
    public class MedicalRecordSearchResponseDTO
    {
        public Guid Id { get; set; }

        public Guid ConsultationMeetingId { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
    }
}
