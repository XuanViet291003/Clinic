using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class MedicalRecordRepository : RepositoryBase<MedicalRecord>
    {
        public MedicalRecordRepository(ClinicDbContext context) : base(context) { }
    }
}
