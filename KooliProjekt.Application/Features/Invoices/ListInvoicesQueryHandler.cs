using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _dbContext;
        public ListInvoicesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<InvoiceDto>>();
            response.Value = PagedResult<InvoiceDto>.Empty(request.PageSize);

            if(request.UserId <= 0)
            {
                return response;
            }

            if(request.InvoiceDateFrom.HasValue && request.InvoiceDateTo.HasValue && request.InvoiceDateFrom > request.InvoiceDateTo)
            {
                return response;
            }

            var query = _dbContext.Invoices.AsQueryable();

            if(request.UserId.HasValue)
            {
                query = query.Where(invoice => invoice.UserId == request.UserId.Value);
            }

            if(request.InvoiceDateFrom.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate >= request.InvoiceDateFrom.Value);
            }

            if(request.InvoiceDateTo.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate <= request.InvoiceDateTo.Value);
            }

            if(request.DueDateFrom.HasValue)
            {
                query = query.Where(invoice => invoice.Duedate >= request.DueDateFrom.Value);
            }

            if(request.DueDateTo.HasValue)
            {
                query = query.Where(invoice => invoice.Duedate <= request.DueDateTo.Value);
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
