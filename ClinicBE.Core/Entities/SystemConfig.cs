using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("SystemConfig")]
    public class SystemConfig : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }

        [ForeignKey("ParentId")]
        public SystemConfig? ParentSystemConfig { get; set; }
        public List<SystemConfig> ChildSystemConfigs { get; set; } = new List<SystemConfig>();
    }
}
