using System;

namespace ClinicBE.Core.DTOs.Entities.PrescriptionMedicine
{
    public class PrescriptionMedicineCreateOrUpdateRequestDTO
    {
        public Guid? Id { get; set; }
        public Guid MedicineId { get; set; }
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}

