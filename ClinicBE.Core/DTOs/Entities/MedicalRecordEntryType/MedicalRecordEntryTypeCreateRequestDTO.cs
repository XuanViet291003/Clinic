namespace ClinicBE.Core.DTOs.Entities.MedicalRecordEntryType
{
    public class MedicalRecordEntryTypeCreateRequestDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DefaultUnit { get; set; } = string.Empty;
    }
}
