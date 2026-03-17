using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class PrescriptionMedicineRepository : RepositoryBase<PrescriptionMedicine>
    {
        public PrescriptionMedicineRepository(ClinicDbContext context) : base(context) { }
    }
}
