using ClinicBE.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBE.Core.Entities
{
    [Table("Permission")]
    public class Permission : ICreatedEntityBase, IDeletedEntityBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool SyncWithRole { get; set; }

        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }


        [ForeignKey("ParentId")]
        public Permission? ParentPermission { get; set; }
        public List<Permission> ChildPermissions { get; set; } = new List<Permission>();
        public List<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
