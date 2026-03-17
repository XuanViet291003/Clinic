using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicBE.Core.DTOs.Entities.MedicalRecordDetail
{
    public class MedicalRecordDetailCreateOrUpdateRequestDTO
    {
        public Guid? Id { get; set; }

        public Guid? MedicalRecordId { get; set; }
        public Guid MedicalRecordEntryTypeId { get; set; }

        public string Value { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
