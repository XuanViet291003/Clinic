using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("PrescriptionMedicine")]
    public class PrescriptionMedicine : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid PrescriptionId { get; set; }
        public Guid MedicineId { get; set; }

        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [ForeignKey("PrescriptionId")]
        [InverseProperty("PrescriptionMedicines")]
        public Prescription? Prescription { get; set; }
        [ForeignKey("MedicineId")]
        [InverseProperty("PrescriptionMedicines")]
        public Medicine? Medicine { get; set; }
    }
}
