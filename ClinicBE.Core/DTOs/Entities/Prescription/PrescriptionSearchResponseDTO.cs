using System;

namespace ClinicBE.Core.DTOs.Entities.Prescription
{
    public class PrescriptionSearchResponseDTO
    {
        public Guid Id { get; set; }
        public Guid? MedicalRecordId { get; set; }
        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
    }
}

