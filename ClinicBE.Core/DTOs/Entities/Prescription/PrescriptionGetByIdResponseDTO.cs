using System;
using System.Collections.Generic;
using ClinicBE.Core.DTOs.Entities.PrescriptionMedicine;

namespace ClinicBE.Core.DTOs.Entities.Prescription
{
    public class PrescriptionGetByIdResponseDTO
    {
        public Guid Id { get; set; }
        public Guid? MedicalRecordId { get; set; }
        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<PrescriptionMedicineGetByIdResponseDTO> PrescriptionMedicines { get; set; } = new List<PrescriptionMedicineGetByIdResponseDTO>();
    }
}
