namespace ClinicBE.Core.DTOs.Entities.Consultation
{
    public class ConsultationCreateByPatientRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        //Consultation meeting infos
        public Guid? ConsultationMeetingTypeId { get; set; }
        public DateTime? FromDate { get; set; }
    }
}
