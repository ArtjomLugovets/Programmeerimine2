using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Bookings
{
    internal class ListBookingQueryHandler : IRequestHandler<ListBookingQuery, OperationResult<PagedResult<BookingDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ListBookingQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<OperationResult<PagedResult<BookingDto>>> Handle(ListBookingQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<BookingDto>>();
            response.Value = await _unitOfWork.BookingRepository.Query
                .AsNoTracking()
                .Select(booking => new BookingDto
                {
                    Id = booking.Id,
                    Started = booking.Started,
                    Finished = booking.Finished,
                    StartKm = booking.StartKm,
                    FinishKm = booking.FinishKm,
                    KmRate = booking.KmRate,
                    HourlyRate = booking.HourlyRate,
                    CarId = booking.CarId,
                    UserId = booking.UserId
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
