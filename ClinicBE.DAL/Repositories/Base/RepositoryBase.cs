using ClinicBE.Core.Entities.Base;
using ClinicBE.DAL.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ClinicBE.DAL.Repositories.Base
{
    public class RepositoryBase<T> where T : class
    {
        protected readonly ClinicDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public RepositoryBase(ClinicDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> GetAll(bool active = true, bool tracking = true)
        {
            IQueryable<T> query = _dbSet;

            if (active && typeof(IDeletedEntityBase).IsAssignableFrom(typeof(T)))
            {
                query = query.Where(e => !((IDeletedEntityBase)e).IsDeleted);
            }

            return tracking ? query : query.AsNoTracking();
        }

        public T? GetById(Guid id, bool active = true)
        {
            var entity = _dbSet.Find(id);
            if (entity == null) return null;
            if (active && entity is IDeletedEntityBase deletedEntity)
            {
                return deletedEntity.IsDeleted ? null : entity;
            }
            return entity;
        }

        public async Task<T?> GetByIdAsync(Guid id, bool active = true)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null) return null;
            if (active && entity is IDeletedEntityBase deletedEntity)
            {
                return deletedEntity.IsDeleted ? null : entity;
            }
            return entity;
        }

        public async Task AddAsync(T entity, Guid? userId = null)
        {
            if (entity is ICreatedEntityBase createdEntity)
            {
                createdEntity.CreatedOn = DateTime.Now;
                if (userId.HasValue) createdEntity.CreatedBy = userId.Value;
            }

            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void DeleteById(object id, Guid? userId = null, bool softDelete = true)
        {
            var entity = _dbSet.Find(id);
            if (entity == null) return;
            this.Delete(entity, userId, softDelete);
        }

        public async Task DeleteByIdAsync(object id, Guid? userId = null, bool softDelete = true)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null) return;
            this.Delete(entity, userId, softDelete);
        }

        public void Delete(T entity, Guid? userId = null, bool softDelete = true)
        {
            if (softDelete && entity is IDeletedEntityBase softDeleteEntity)
            {
                softDeleteEntity.IsDeleted = true;
                softDeleteEntity.DeletedOn = DateTime.Now;
                if (userId.HasValue) softDeleteEntity.DeletedBy = userId.Value;
                _dbSet.Update(entity);
            }
            else
            {
                _dbSet.Remove(entity);
            }
        }

        public void SaveChanges() => _context.SaveChanges();
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public bool IsActive(T? entity)
        {
            if (entity == null) return false;

            if (entity is IDeletedEntityBase softDeleteEntity)
            {
                if (softDeleteEntity.IsDeleted) return false;
            }

            return true;
        }
    }
}
