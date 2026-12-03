using KooliProjekt.Application.Infrastructure.Paging;
using System;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        public ApplicationDbContext DbContext { get; private set; }

        public BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await DbContext.AddAsync(entity);
            await DbContext.SaveChangesAsync();
            return entity;
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = DbContext.Set<T>().Find(id);
            if (entity != null)
            {
                DbContext.Set<T>().Remove(entity);
                DbContext.SaveChanges();
            }
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await DbContext.FindAsync<T>(id);
        }

        public virtual async Task<PagedResult<T>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Set<T>().GetPagedAsync(pageNumber, pageSize);
        }

        public virtual async Task UpdateAsync(T entity)
        {
            DbContext.Update(entity);
            await DbContext.SaveChangesAsync();
        }
    }
}
