using System;

namespace ClinicBE.Core.DTOs.Entities.Prescription
{
    public class PrescriptionSearchRequestDTO
    {
        public string? Keyword { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }
    }
}
