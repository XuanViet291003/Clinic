using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.DAL.Repositories
{
    public class UserSessionRepository : RepositoryBase<UserSession>
    {
        public UserSessionRepository(ClinicDbContext context) : base(context) { }

        public async Task<UserSession?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await GetAll().FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
        }

        public async Task RemoveExpiredByUserIdAsync(Guid userId)
        {
            var listExpiredSession = await GetAll().Where(x => x.UserId == userId && x.ExpiresOn <= DateTime.Now).ToListAsync();
            foreach (var session in listExpiredSession)
            {
                Delete(session);
            }
            await SaveChangesAsync();
        }
    }
}
