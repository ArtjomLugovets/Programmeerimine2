using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    internal class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarDto>>>
    {
        private readonly ApplicationDbContext _context;
        public ListCarsQueryHandler(ApplicationDbContext context) => _context = context;

        public async Task<OperationResult<PagedResult<CarDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PagedResult<CarDto>>
            {
                Value = PagedResult<CarDto>.Empty(request.PageSize)
            };
            if (request.CarModelId.HasValue && request.CarModelId <= 0) return response;

            var query = _context.Cars.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.RegistrationNumber))
            {
                var registration = request.RegistrationNumber.Trim();
                query = query.Where(x => x.RegistrationNumber.Contains(registration));
            }
            if (request.CarModelId.HasValue) query = query.Where(x => x.CarModelId == request.CarModelId.Value);
            if (!string.IsNullOrWhiteSpace(request.CarModelName))
            {
                var modelName = request.CarModelName.Trim();
                query = query.Where(x => x.CarModel.Name.Contains(modelName));
            }
            if (request.HasBookings.HasValue)
                query = request.HasBookings.Value ? query.Where(x => x.Bookings.Any()) : query.Where(x => !x.Bookings.Any());

            response.Value = await query.OrderBy(x => x.RegistrationNumber)
                .Select(x => new CarDto { Id = x.Id, RegistrationNumber = x.RegistrationNumber, CarModelId = x.CarModelId })
                .GetPagedAsync(request.Page, request.PageSize);
            return response;
        }
    }
}
