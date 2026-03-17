using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class InvoiceDetailRepository : RepositoryBase<InvoiceDetail>
    {
        public InvoiceDetailRepository(ClinicDbContext context) : base(context) { }

        public IQueryable<InvoiceDetail> GetByInvoiceId(Guid invoiceId, bool isTracking = false, bool includeDeleted = false)
        {
            return GetAll(isTracking, includeDeleted).Where(x => x.InvoiceId == invoiceId);
        }
    }
}
