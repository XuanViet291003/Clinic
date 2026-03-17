using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class UserRoleRepository : RepositoryBase<UserRole>
    {
        public UserRoleRepository(ClinicDbContext context) : base(context) { }

        public IQueryable<UserRole> GetByUserId(Guid userId, bool active = true, bool tracking = true)
        {
            return GetAll(active, tracking).Where(ur => ur.UserId == userId);
        }
    }
}
