namespace ClinicBE.Core.Entities.Base
{
    public interface ICreatedEntityBase
    {
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
    }
}
