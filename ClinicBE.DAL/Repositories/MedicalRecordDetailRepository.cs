using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class MedicalRecordDetailRepository : RepositoryBase<MedicalRecordDetail>
    {
        public MedicalRecordDetailRepository(ClinicDbContext context) : base(context) { }
    }
}
