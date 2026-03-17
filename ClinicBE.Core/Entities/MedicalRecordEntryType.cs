using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("MedicalRecordEntryType")]
    public class MedicalRecordEntryType : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DefaultUnit { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [InverseProperty("MedicalRecordEntryType")]
        public List<MedicalRecordDetail> MedicalRecordDetails { get; set; } = new List<MedicalRecordDetail>();
    }
}
