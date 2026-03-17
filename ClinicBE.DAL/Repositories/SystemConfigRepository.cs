using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class SystemConfigRepository : RepositoryBase<SystemConfig>
    {
        public SystemConfigRepository(ClinicDbContext context) : base(context) { }
    }
}
