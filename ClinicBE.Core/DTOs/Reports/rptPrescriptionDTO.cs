using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicBE.Core.DTOs.Reports
{
    public class rptPrescriptionDTO
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
