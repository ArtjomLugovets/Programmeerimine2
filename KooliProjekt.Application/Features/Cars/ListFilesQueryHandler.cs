using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, IReadOnlyList<StoredFileInfo>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileClient _fileClient;

        public ListFilesQueryHandler(IUnitOfWork unitOfWork, IFileClient fileClient)
        {
            _unitOfWork = unitOfWork;
            _fileClient = fileClient;
        }

        public async Task<IReadOnlyList<StoredFileInfo>> Handle(
            ListFilesQuery request,
            CancellationToken cancellationToken)
        {
            var carExists = await _unitOfWork.CarRepository.Query.AnyAsync(car => car.Id == request.CarId, cancellationToken);
            if (!carExists)
            {
                return new List<StoredFileInfo>();
            }

            return await _fileClient.List(FileStore.CarImages);
        }
    }
}
