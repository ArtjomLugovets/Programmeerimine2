using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.Invoices
{
    public class ListInvoicesQuery : IRequest<OperationResult<PagedResult<InvoiceDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int? UserId { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? Duedate { get; set; }

        public bool? IsPaid { get; set; }
    }
}
