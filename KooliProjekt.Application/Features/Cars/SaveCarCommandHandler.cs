using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveCarCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
           var result = new OperationResult();

            var carModelExists = await _unitOfWork.CarModelRepository.Query
                .AnyAsync(carModel => carModel.Id == request.CarModelId);
            if (!carModelExists)
            {
                return result.AddPropertyError("CarModelId", "Cannot find car model with ID " + request.CarModelId);
            }

            var car = new Car();

            if (request.Id == 0)
            {
                await _unitOfWork.CarRepository.AddAsync(car, cancellationToken);
            }
            else
            {
                car = await _unitOfWork.CarRepository.GetByIdAsync(request.Id);
            }

            car.RegistrationNumber = request.RegistrationNumber;
            car.CarModelId = request.CarModelId;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
