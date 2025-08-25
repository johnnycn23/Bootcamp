using MediatR;

namespace Bootcamp.Application.Auth.Commands
{
    public record GenerateJwtTokenCommand(string Email, string Name) : IRequest<string>;
}
