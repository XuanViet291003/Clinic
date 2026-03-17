using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class ConsultationRepository : RepositoryBase<Consultation>
    {
        public ConsultationRepository(ClinicDbContext context) : base(context) { }
    }
}
