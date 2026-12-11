using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveInvoiceCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _unitOfWork.UserRepository.Query
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var invoice = new Invoice();

            if (request.Id == 0)
            {
                await _unitOfWork.InvoiceRepository.AddAsync(invoice, cancellationToken);
            }
            else
            {
                invoice = await _unitOfWork.InvoiceRepository.GetByIdAsync(request.Id);
            }

            invoice.InvoiceDate = request.InvoiceDate;
            invoice.Duedate = request.Duedate;
            invoice.UserId = request.UserId;
            invoice.IsPaid = request.IsPaid;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
