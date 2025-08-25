using Bootcamp.Domain.Models;

namespace Bootcamp.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserModel>?> GetAllUserAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);

        Task BulkCreateUserAsync(List<UserModel> userModels, CancellationToken cancellationToken);
    }
}
