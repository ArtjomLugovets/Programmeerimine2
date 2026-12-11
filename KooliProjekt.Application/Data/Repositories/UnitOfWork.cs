using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext, IUserRepository userRepository,
            IInvoiceRepository invoiceRepository, IInvoiceLineRepository invoiceLineRepository,
            IBookingRepository bookingRepository, ICarRepository carRepository, ICarModelRepository carModelRepository)
        {
            _dbContext = dbContext;
            UserRepository = userRepository;
            InvoiceRepository = invoiceRepository;
            InvoiceLineRepository = invoiceLineRepository;
            BookingRepository = bookingRepository;
            CarRepository = carRepository;
            CarModelRepository = carModelRepository;
        }

        public IUserRepository UserRepository { get; }
        public IInvoiceRepository InvoiceRepository { get; }
        public IInvoiceLineRepository InvoiceLineRepository { get; }
        public IBookingRepository BookingRepository { get; }
        public ICarRepository CarRepository { get; }
        public ICarModelRepository CarModelRepository { get; }

        public void BeginTransaction() => _dbContext.Database.BeginTransaction();
        public void Commit() { _dbContext.SaveChanges(); _dbContext.Database.CommitTransaction(); }
        public void Rollback() => _dbContext.Database.RollbackTransaction();
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _dbContext.SaveChangesAsync(cancellationToken);
    }
}
