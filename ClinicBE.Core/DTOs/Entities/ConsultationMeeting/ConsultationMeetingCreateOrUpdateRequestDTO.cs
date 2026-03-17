namespace ClinicBE.Core.DTOs.Entities.ConsultationMeeting
{
    public class ConsultationMeetingCreateOrUpdateRequestDTO
    {
        public Guid? Id { get; set; }

        public Guid? ConsultationId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? ConsultationMeetingTypeId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
