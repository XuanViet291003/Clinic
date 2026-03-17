using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class PrescriptionRepository : RepositoryBase<Prescription>
    {
        public PrescriptionRepository(ClinicDbContext context) : base(context) { }
    }
}
