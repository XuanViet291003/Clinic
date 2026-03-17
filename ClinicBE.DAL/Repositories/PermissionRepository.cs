using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class PermissionRepository : RepositoryBase<Permission>
    {
        public PermissionRepository(ClinicDbContext context) : base(context) { }

        public IQueryable<Permission> GetByRoleId(Guid roleId, bool isTracking = false, bool includeDeleted = false)
        {
            return GetAll(isTracking, includeDeleted).Where(p => p.RolePermissions.Any(rp => rp.RoleId == roleId));
        }
    }
}
