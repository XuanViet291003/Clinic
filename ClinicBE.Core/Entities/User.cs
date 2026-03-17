using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("User")]
    public class User : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string HealthInsuranceNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        public List<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        [InverseProperty("Patient")]
        public List<Prescription> PatientPrescriptions { get; set; } = new List<Prescription>();

        [InverseProperty("Doctor")]
        public List<Prescription> DoctorPrescriptions { get; set; } = new List<Prescription>();
        public List<UserSession> UserSessions { get; set; } = new List<UserSession>();
        [InverseProperty("Patient")]
        public List<Consultation> PatientConsultations { get; set; } = new List<Consultation>();

        [InverseProperty("Doctor")]
        public List<Consultation> DoctorConsultations { get; set; } = new List<Consultation>();
        public List<ConsultationMeeting> DoctorConsultationMeetings { get; set; } = new List<ConsultationMeeting>();
    }
}
