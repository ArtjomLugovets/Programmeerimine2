using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    internal class ListInvoicesQueryHandler : IRequestHandler<ListInvoicesQuery, OperationResult<PagedResult<InvoiceDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ListInvoicesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<InvoiceDto>>();
            response.Value = PagedResult<InvoiceDto>.Empty(request.PageSize);

            if(request.UserId <= 0)
            {
                return response;
            }

            if(request.InvoiceDate.HasValue && request.InvoiceDate.Value > System.DateTime.Now)
            {
                return response;
            }

            var query = _unitOfWork.InvoiceRepository.Query.AsQueryable();

            if(request.UserId.HasValue)
            {
                query = query.Where(invoice => invoice.UserId == request.UserId.Value);
            }

            if(request.InvoiceDate.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate >= request.InvoiceDate.Value);
            }

            if(request.Duedate.HasValue)
            {
                query = query.Where(invoice => invoice.Duedate == request.Duedate.Value);
            }

            if(request.IsPaid.HasValue)
            {
                query = query.Where(invoice => invoice.IsPaid == request.IsPaid.Value);
            }

            response.Value = await query
                .Select(invoice => new InvoiceDto
                {
                    Id = invoice.Id,
                    InvoiceDate = invoice.InvoiceDate,
                    Duedate = invoice.Duedate,
                    UserId = invoice.UserId,
                    IsPaid = invoice.IsPaid
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
