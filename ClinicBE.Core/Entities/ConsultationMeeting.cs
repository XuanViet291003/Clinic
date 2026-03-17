using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("ConsultationMeeting")]
    public class ConsultationMeeting : ICreatedEntityBase, IDeletedEntityBase
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid ConsultationId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? ConsultationMeetingTypeId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [ForeignKey("ConsultationId")]
        [InverseProperty("ConsultationMeetings")]
        public Consultation? Consultation { get; set; }
        [ForeignKey("DoctorId")]
        public User? Doctor { get; set; }
        [InverseProperty("ConsultationMeeting")]
        public List<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
        [InverseProperty("ConsultationMeeting")]
        public List<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
        [ForeignKey("ConsultationMeetingTypeId")]
        [InverseProperty("ConsultationMeetings")]
        public ConsultationMeetingType? ConsultationMeetingType { get; set; }
    }
}
