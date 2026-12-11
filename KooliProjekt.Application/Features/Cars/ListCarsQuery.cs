using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQuery : IRequest<OperationResult<PagedResult<CarDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string RegistrationNumber { get; set; }
        public int? CarModelId { get; set; }
        public string CarModelName { get; set; }
        public bool? HasBookings { get; set; }
    }
}
