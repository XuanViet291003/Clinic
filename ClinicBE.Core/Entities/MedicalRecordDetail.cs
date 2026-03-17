using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("MedicalRecordDetail")]
    public class MedicalRecordDetail : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid MedicalRecordId { get; set; }
        public Guid MedicalRecordEntryTypeId { get; set; }

        public string Value { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [ForeignKey("MedicalRecordId")]
        [InverseProperty("MedicalRecordDetails")]
        public MedicalRecord? MedicalRecord { get; set; }
        [ForeignKey("MedicalRecordEntryTypeId")]
        [InverseProperty("MedicalRecordDetails")]
        public MedicalRecordEntryType? MedicalRecordEntryType { get; set; }
    }
}
