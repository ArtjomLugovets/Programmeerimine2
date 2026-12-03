namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext,
            IInvoiceRepository invoiceRepository)
        {
            _dbContext = dbContext;
            InvoiceRepository = invoiceRepository;
        }

        public IInvoiceRepository InvoiceRepository { get; }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }
    }
}
