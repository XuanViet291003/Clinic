using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("MedicalRecord")]
    public class MedicalRecord : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid ConsultationMeetingId { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [ForeignKey("ConsultationMeetingId")]
        [InverseProperty("MedicalRecords")]
        public ConsultationMeeting? ConsultationMeeting { get; set; }
        [InverseProperty("MedicalRecord")]
        public List<MedicalRecordDetail> MedicalRecordDetails { get; set; } = new List<MedicalRecordDetail>();
    }
}
