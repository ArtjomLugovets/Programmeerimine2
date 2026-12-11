using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Bookings
{
    internal class SaveBookingCommandHandler : IRequestHandler<SaveBookingCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveBookingCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveBookingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _unitOfWork.UserRepository.Query
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var carExists = await _unitOfWork.CarRepository.Query
                .AnyAsync(car => car.Id == request.CarId);
            if (!carExists)
            {
                return result.AddPropertyError("CarId", "Cannot find car with ID " + request.CarId);
            }

            var booking = new Booking();

            if (request.Id == 0)
            {
                await _unitOfWork.BookingRepository.AddAsync(booking, cancellationToken);
            }
            else
            {
                booking = await _unitOfWork.BookingRepository.GetByIdAsync(request.Id);
            }

            booking.Started = request.Started;
            booking.Finished = request.Finished;
            booking.StartKm = request.StartKm;
            booking.FinishKm = request.FinishKm;
            booking.KmRate = request.KmRate;
            booking.HourlyRate = request.HourlyRate;
            booking.CarId = request.CarId;
            booking.UserId = request.UserId;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
