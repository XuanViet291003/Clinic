using ClinicBE.Core.DTOs.Base;

namespace ClinicBE.Core.DTOs.Entities.ConsultationMeeting
{
    public class ConsultationMeetingSearchRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
    }
}
