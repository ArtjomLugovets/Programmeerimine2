using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class DeleteCarCommandHandler : IRequestHandler<DeleteCarCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        public DeleteCarCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<OperationResult> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
        {
            await _context.Cars.Where(car => car.Id == request.Id).ExecuteDeleteAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
