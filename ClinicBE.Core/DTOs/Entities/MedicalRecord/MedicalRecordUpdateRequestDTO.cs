using ClinicBE.Core.DTOs.Entities.MedicalRecordDetail;

namespace ClinicBE.Core.DTOs.Entities.MedicalRecord
{
    public class MedicalRecordUpdateRequestDTO
    {
        public Guid Id { get; set; }

        public Guid ConsultationMeetingId { get; set; }

        public string Description { get; set; } = string.Empty;

        public List<MedicalRecordDetailCreateOrUpdateRequestDTO> MedicalRecordDetails { get; set; } = new List<MedicalRecordDetailCreateOrUpdateRequestDTO>();
    }
}
