namespace ClinicBE.Core.DTOs.Entities.ConsultationMeeting
{
    public class ConsultationMeetingGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid ConsultationId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? ConsultationMeetingTypeId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string Status { get; set; } = string.Empty;

        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string ConsultationMeetingTypeName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;

        public bool AllowUpdate { get; set; }
        public bool AllowMarkAsProcessing { get; set; }
        public bool AllowMarkAsCompleted { get; set; }
        public bool AllowDelete { get; set; }
    }
}
