using Bootcamp.Application.User.Commands;
using Bootcamp.Domain.Interfaces;
using MediatR;

namespace Bootcamp.Application.User.Handlers
{
    public class BulkCreateUserHandler(IUserRepository userRepository) : IRequestHandler<BulkCreateUserCommand>
    {
        private readonly IUserRepository _userRepository = userRepository;

        public async Task Handle(BulkCreateUserCommand request, CancellationToken cancellationToken = default)
        {
            if (request.UserModels == null || !request.UserModels.Any())
            {
                throw new ArgumentException("User models cannot be null or empty.", nameof(request.UserModels));
            }

            await _userRepository.BulkCreateUserAsync(request.UserModels, cancellationToken);
        }
    }
}
