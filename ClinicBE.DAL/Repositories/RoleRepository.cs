using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class RoleRepository : RepositoryBase<Role>
    {
        public RoleRepository(ClinicDbContext context) : base(context) { }

        public IQueryable<Role> GetByListId(List<Guid> ids, bool active = true, bool tracking = true)
        {
            return GetAll(active, tracking).Where(r => ids.Contains(r.Id));
        }
    }
}
