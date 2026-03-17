using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class PaymentTransactionRepository : RepositoryBase<PaymentTransaction>
    {
        public PaymentTransactionRepository(ClinicDbContext context) : base(context) { }
    }
}

