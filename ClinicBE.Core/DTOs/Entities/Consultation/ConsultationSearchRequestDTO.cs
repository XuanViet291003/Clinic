using ClinicBE.Core.DTOs.Base;

namespace ClinicBE.Core.DTOs.Entities.Consultation
{
    public class ConsultationSearchRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public Guid? PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? CreatedBy { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
    }
}
