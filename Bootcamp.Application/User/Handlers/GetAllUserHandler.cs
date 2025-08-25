using Bootcamp.Application.User.Queries;
using Bootcamp.Domain.Interfaces;
using Bootcamp.Domain.Models;
using MediatR;

namespace Bootcamp.Application.User.Handlers
{
    public class GetAllUserHandler(IUserRepository userRepository) : IRequestHandler<GetAllUserQuery, List<UserModel>?>
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task<List<UserModel>?> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            var result = await _userRepository.GetAllUserAsync(request.PageNumber, request.PageSize, cancellationToken);

            return result;
        }
    }
}
