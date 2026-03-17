using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class MedicalRecordEntryTypeRepository : RepositoryBase<MedicalRecordEntryType>
    {
        public MedicalRecordEntryTypeRepository(ClinicDbContext context) : base(context) { }
    }
}
