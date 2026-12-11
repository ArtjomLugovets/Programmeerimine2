using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.CarModels
{
    internal class GetCarModelsQueryHandler : IRequestHandler<GetCarModelsQuery, OperationResult<CarModelDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCarModelsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<CarModelDto>> Handle(GetCarModelsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<CarModelDto>();
            response.Value = await _unitOfWork.CarModelRepository.Query
                .Where(carModel => carModel.Id == request.Id)
                .Select(carModel => new CarModelDto
                {
                    Id = carModel.Id,
                    Name = carModel.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}
