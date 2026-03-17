using ClinicBE.Core.DTOs.Entities.ConsultationMeeting;

namespace ClinicBE.Core.DTOs.Entities.Consultation
{
    public class ConsultationCreateRequestDTO
    {
        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public List<ConsultationMeetingCreateOrUpdateRequestDTO> ConsultationMeetings { get; set; } = new List<ConsultationMeetingCreateOrUpdateRequestDTO>();
    }
}
