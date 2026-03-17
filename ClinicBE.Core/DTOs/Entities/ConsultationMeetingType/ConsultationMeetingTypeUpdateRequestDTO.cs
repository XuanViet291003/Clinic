namespace ClinicBE.Core.DTOs.Entities.ConsultationMeetingType
{
    public class ConsultationMeetingTypeUpdateRequestDTO
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
    }
}
