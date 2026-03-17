namespace ClinicBE.Core.DTOs.Entities.MedicalRecordDetail
{
    public class MedicalRecordDetailGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public Guid MedicalRecordId { get; set; }
        public Guid MedicalRecordEntryTypeId { get; set; }

        public string Value { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }

        public string MedicalRecordEntryTypeName { get; set; } = string.Empty;
    }
}
