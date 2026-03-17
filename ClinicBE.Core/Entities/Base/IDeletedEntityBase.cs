namespace ClinicBE.Core.Entities.Base
{
    public interface IDeletedEntityBase
    {
        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
        public Guid? DeletedBy { get; set; }
    }
}
