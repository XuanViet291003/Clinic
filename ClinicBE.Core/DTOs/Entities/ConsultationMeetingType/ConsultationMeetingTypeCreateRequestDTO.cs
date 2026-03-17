namespace ClinicBE.Core.DTOs.Entities.ConsultationMeetingType
{
    public class ConsultationMeetingTypeCreateRequestDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
    }
}
