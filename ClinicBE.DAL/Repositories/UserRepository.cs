using ClinicBE.Core.Entities;
using ClinicBE.DAL.DbContexts;
using ClinicBE.DAL.Repositories.Base;
using ClinicBE.DAL.Shared;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.DAL.Repositories
{
    public class UserRepository : RepositoryBase<User>
    {
        public UserRepository(ClinicDbContext context) : base(context) { }

        public async Task<User?> GetByAccountAndPasswordAsync(string account, string password)
        {
            return await GetAll()
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Account == account && u.Password == DTO_Utils.HashPassword(password));
        }
    }
}
