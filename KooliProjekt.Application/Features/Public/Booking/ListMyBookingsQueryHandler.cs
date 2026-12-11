using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Public.Booking;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Bookings
{
    public class ListMyBookingsQueryHandler : IRequestHandler<ListMyBookingsQuery, OperationResult<PagedResult<MyBooking>>>
    {
        private readonly IUserProvider _userProvider;
        private readonly IUnitOfWork _unitOfWork;

        public ListMyBookingsQueryHandler(
            IUserProvider userProvider,
            IUnitOfWork unitOfWork)
        {
            _userProvider = userProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PagedResult<MyBooking>>> Handle(
            ListMyBookingsQuery request,
            CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<MyBooking>>();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                response.AddError("User not found");
                return response;
            }

            response.Value = await _unitOfWork.BookingRepository.Query
                .AsNoTracking()
                .Where(booking => booking.UserId == userId)
                .OrderByDescending(booking => booking.Started)
                .Select(booking => new MyBooking
                {
                    Id = booking.Id,
                    Started = booking.Started,
                    Finished = booking.Finished,
                    StartKm = booking.StartKm,
                    FinishKm = booking.FinishKm,
                    KmRate = booking.KmRate,
                    HourlyRate = booking.HourlyRate,
                    CarId = booking.CarId,
                    RegistrationNumber = booking.Car.RegistrationNumber,
                    CarModelName = booking.Car.CarModel.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return response;
        }
    }
}
