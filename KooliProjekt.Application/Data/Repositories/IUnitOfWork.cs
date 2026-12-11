using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IInvoiceRepository InvoiceRepository { get; }
        IInvoiceLineRepository InvoiceLineRepository { get; }
        IBookingRepository BookingRepository { get; }
        ICarRepository CarRepository { get; }
        ICarModelRepository CarModelRepository { get; }
        void BeginTransaction();
        void Commit();
        void Rollback();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
