using ClinicBE.Core.DTOs.Base;
using System;

namespace ClinicBE.Core.DTOs.Entities.MedicalRecord
{
    public class MedicalRecordSearchRequestDTO : IPaginationRequestDTOBase
    {
        public string Keyword { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000;

        public Guid? ConsultationMeetingId { get; set; }

        public Guid? PatientId { get; set; }
    }
}
