using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public.User
{
    public class UpdateMyUserCommandHandler : IRequestHandler<UpdateMyUserCommand, OperationResult>
    {
        private readonly IUserProvider _userProvider;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMyUserCommandHandler(
            IUserProvider userProvider,
            IUnitOfWork unitOfWork)
        {
            _userProvider = userProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(
            UpdateMyUserCommand request,
            CancellationToken cancellationToken)
        {
            var response = new OperationResult();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                response.AddError("User not found");
                return response;
            }

            var user = await _unitOfWork.UserRepository.Query
                .FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);

            if (user == null)
            {
                response.AddError("User not found");
                return response;
            }

            user.Name = request.Name;
            user.Phone = request.Phone;
            user.Email = request.Email;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return response;
        }
    }
}
