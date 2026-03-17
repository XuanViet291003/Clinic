namespace ClinicBE.Core.DTOs.Entities.Medicine
{
    public class MedicineGetByIdResponseDTO
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
