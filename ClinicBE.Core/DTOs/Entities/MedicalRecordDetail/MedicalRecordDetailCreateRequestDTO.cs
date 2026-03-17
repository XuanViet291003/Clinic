namespace ClinicBE.Core.DTOs.Entities.MedicalRecordDetail
{
    public class MedicalRecordDetailCreateRequestDTO
    {
        public Guid MedicalRecordId { get; set; }
        public Guid MedicalRecordEntryTypeId { get; set; }

        public string Value { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
