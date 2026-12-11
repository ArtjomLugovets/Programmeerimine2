using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public.Cars
{
    public class ListAvailableCarsQuery : IRequest<OperationResult<PagedResult<AvailableCar>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string RegistrationNumber { get; set; }
        public int? CarModelId { get; set; }
        public string CarModelName { get; set; }
    }
}
