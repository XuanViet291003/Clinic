using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;

namespace ClinicBE.DAL.Repositories
{
    public class RolePermissionRepository : RepositoryBase<RolePermission>
    {
        public RolePermissionRepository(ClinicDbContext context) : base(context) { }

    }
}
