using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("Consultation")]
    public class Consultation : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid PatientId { get; set; }
        public Guid? DoctorId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Conclusion { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }


        [ForeignKey("PatientId")]
        public User? Patient { get; set; }

        [ForeignKey("DoctorId")]
        public User? Doctor { get; set; }
        [InverseProperty("Consultation")]
        public List<ConsultationMeeting> ConsultationMeetings { get; set; } = new List<ConsultationMeeting>();
    }
}
