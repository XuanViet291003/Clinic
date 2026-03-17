using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class MedicineRepository : RepositoryBase<Medicine>
    {
        public MedicineRepository(ClinicDbContext context) : base(context) { }
    }
}
