namespace ClinicBE.Core.DTOs.Entities.ConsultationMeetingType
{
    public class ConsultationMeetingTypeGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
