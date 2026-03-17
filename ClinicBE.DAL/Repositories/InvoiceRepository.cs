using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class InvoiceRepository : RepositoryBase<Invoice>
    {
        public InvoiceRepository(ClinicDbContext context) : base(context) { }
    }
}
