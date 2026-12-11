using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.CarModels
{
    public class SaveCarModelCommandHandler : IRequestHandler<SaveCarModelCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveCarModelCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveCarModelCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var carModel = new CarModel();
            
            if(request.Id == 0)
            {
                await _unitOfWork.CarModelRepository.AddAsync(carModel, cancellationToken);
            }
            else
            {
                carModel = await _unitOfWork.CarModelRepository.GetByIdAsync(request.Id);
            }

            carModel.Name = request.Name;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
