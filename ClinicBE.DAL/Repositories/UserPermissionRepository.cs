using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.DAL.Repositories
{
    public class UserPermissionRepository : RepositoryBase<UserPermission>
    {
        PermissionRepository _repoPermission;

        public UserPermissionRepository(
            ClinicDbContext context,
            PermissionRepository repoPermission
            ) : base(context)
        {
            _repoPermission = repoPermission;
        }

        public async Task<bool> CheckByCodeAsync(string roleCode, Guid userId)
        {
            try
            {
                return
                    await GetAll(true, false)
                    .AnyAsync(
                        x =>
                        x.UserId == userId
                        && !x.IsDeleted
                        && x.Permission != null
                        && x.Permission.Code == roleCode
                    );
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<string>> CheckByListCodeAsync(Guid userId, params string[] roleCodes)
        {
            var result = new List<string>();
            try
            {
                result = await GetAll(true, false)
                    .Where(
                        x =>
                        x.UserId == userId
                        && !x.IsDeleted
                        && x.Permission != null
                        && roleCodes.Contains(x.Permission.Code)
                    )
                    .Select(x => x.Permission == null ? "" : x.Permission.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .ToListAsync();
            }
            catch { }
            return result;
        }

        public IQueryable<UserPermission> GetByUserId(Guid userId, bool active = true, bool tracking = true)
        {
            return GetAll(active, tracking)
                .Where(x => x.UserId == userId);
        }
    }
}
