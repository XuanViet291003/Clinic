namespace ClinicBE.Core.DTOs.Entities.Medicine
{
    public class MedicineCreateRequestDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
