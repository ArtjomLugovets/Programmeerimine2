using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, StoredFile>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public GetFileCommandHandler(IUnitOfWork unitOfWork, IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<StoredFile> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var carExists = await _unitOfWork.CarRepository.Query
                .AnyAsync(car => car.Id == request.CarId, cancellationToken);

            if (!carExists)
            {
                return null;
            }

            return await _fileClient.Get(
                FileStore.CarImages,
                request.CarId);
        }
    }
}
