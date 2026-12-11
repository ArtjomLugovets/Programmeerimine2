using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        IQueryable<T> Query { get; }
        Task<PagedResult<T>> ListAsync(int pageNumber, int pageSize);
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
