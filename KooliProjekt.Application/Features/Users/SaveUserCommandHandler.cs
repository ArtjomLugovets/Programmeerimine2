using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var user = new User();

            if (request.Id == 0)
            {
                await _unitOfWork.UserRepository.AddAsync(user, cancellationToken);
            }
            else
            {
                user = await _unitOfWork.UserRepository.GetByIdAsync(request.Id);
            }

            user.Name = request.Name;
            user.Phone = request.Phone;
            user.Email = request.Email;
            user.IsAdmin = request.IsAdmin;
            user.Password = request.Password;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }
    }
}
