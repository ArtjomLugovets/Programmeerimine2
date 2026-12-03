namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IInvoiceRepository InvoiceRepository { get; }
        void Commit();
    }
}
