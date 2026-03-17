namespace ClinicBE.Core.DTOs.Entities.MedicalRecordEntryType
{
    public class MedicalRecordEntryTypeGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DefaultUnit { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
