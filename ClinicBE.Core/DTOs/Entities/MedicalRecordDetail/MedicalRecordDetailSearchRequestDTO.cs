using ClinicBE.Core.DTOs.Base;

namespace ClinicBE.Core.DTOs.Entities.MedicalRecordDetail
{
    public class MedicalRecordDetailSearchRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
    }
}
