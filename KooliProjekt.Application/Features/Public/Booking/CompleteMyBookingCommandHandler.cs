using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Features.Public.Booking;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.Bookings
{
    public class CompleteMyBookingCommandHandler : IRequestHandler<CompleteMyBookingCommand, OperationResult>
    {
        private readonly IUserProvider _userProvider;
        private readonly IUnitOfWork _unitOfWork;

        public CompleteMyBookingCommandHandler(
            IUserProvider userProvider,
            IUnitOfWork unitOfWork)
        {
            _userProvider = userProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(
            CompleteMyBookingCommand request,
            CancellationToken cancellationToken)
        {
            var response = new OperationResult();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                response.AddError("User not found");
                return response;
            }

            var booking = await _unitOfWork.BookingRepository.Query
                .FirstOrDefaultAsync(
                    booking => booking.Id == request.Id &&
                               booking.UserId == userId,
                    cancellationToken);

            if (booking == null)
            {
                response.AddError("Booking not found.");
                return response;
            }

            var now = DateTime.Now;

            if (booking.Started > now || booking.Finished <= now)
            {
                response.AddError("Only active bookings can be completed.");
                return response;
            }

            if (request.FinishKm < booking.StartKm)
            {
                response.AddError("Finish mileage cannot be lower than start mileage.");
                return response;
            }

            booking.FinishKm = request.FinishKm;
            booking.Finished = now;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return response;
        }
    }
}
