using System;
using System.Collections.Generic;
using ClinicBE.Core.DTOs.Entities.PrescriptionMedicine;

namespace ClinicBE.Core.DTOs.Entities.Prescription
{
    public class PrescriptionUpdateRequestDTO
    {
        public Guid Id { get; set; }
        public Guid? MedicalRecordId { get; set; }
        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<PrescriptionMedicineCreateOrUpdateRequestDTO> PrescriptionMedicines { get; set; } = new List<PrescriptionMedicineCreateOrUpdateRequestDTO>();
    }
}

