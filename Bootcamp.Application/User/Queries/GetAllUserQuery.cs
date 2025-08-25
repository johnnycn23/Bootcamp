using Bootcamp.Domain.Models;
using MediatR;

namespace Bootcamp.Application.User.Queries
{
    public record GetAllUserQuery(int PageNumber = 1, int PageSize = 10) : IRequest<List<UserModel>?>;
}
