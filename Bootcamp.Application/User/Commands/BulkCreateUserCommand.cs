using Bootcamp.Domain.Models;
using MediatR;

namespace Bootcamp.Application.User.Commands
{
    public record BulkCreateUserCommand(List<UserModel> UserModels) : IRequest;
}
