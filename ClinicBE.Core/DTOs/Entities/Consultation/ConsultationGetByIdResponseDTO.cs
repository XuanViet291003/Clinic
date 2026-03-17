using ClinicBE.Core.DTOs.Entities.ConsultationMeeting;

namespace ClinicBE.Core.DTOs.Entities.Consultation
{
    public class ConsultationGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Conclusion { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public List<ConsultationMeetingGetByIdResponseDTO> ConsultationMeetings { get; set; } = new List<ConsultationMeetingGetByIdResponseDTO>();

        public bool AllowUpdate { get; set; }
        public bool AllowApprove { get; set; }
        public bool AllowMarkAsComplete { get; set; }
    }
}
