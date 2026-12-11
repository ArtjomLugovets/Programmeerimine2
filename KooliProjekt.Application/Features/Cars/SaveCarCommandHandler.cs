using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _context;

        public SaveCarCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
           var result = new OperationResult();

            var carModelExists = await _context.CarModels
                .AnyAsync(carModel => carModel.Id == request.CarModelId);
            if (!carModelExists)
            {
                return result.AddPropertyError("CarModelId", "Cannot find car model with ID " + request.CarModelId);
            }

            var car = new Car();

            if (request.Id == 0)
            {
                _context.Cars.Add(car);
            }
            else
            {
                car = await _context.Cars.FindAsync(new object[] { request.Id }, cancellationToken);
            }

            car.RegistrationNumber = request.RegistrationNumber;
            car.CarModelId = request.CarModelId;

            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
