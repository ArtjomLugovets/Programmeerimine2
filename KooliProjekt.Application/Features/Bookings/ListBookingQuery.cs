using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Bookings
{
    public class ListBookingQuery : IRequest<OperationResult<PagedResult<BookingDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? UserId { get; set; }
        public int? CarId { get; set; }
        public DateTime? StartedFrom { get; set; }
        public DateTime? StartedTo { get; set; }
        public DateTime? FinishedFrom { get; set; }
        public DateTime? FinishedTo { get; set; }
        public decimal? MinStartKm { get; set; }
        public decimal? MaxStartKm { get; set; }
    }
}
