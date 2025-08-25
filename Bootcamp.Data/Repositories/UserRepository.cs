using Bootcamp.Data.Contexts;
using Bootcamp.Domain.Interfaces;
using Bootcamp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Bootcamp.Data.Repositories
{
    public class UserRepository(BootcampWriteContext bootcampWriteContext, BootcampReadContext bootcampReadContext) : IUserRepository
    {
        private readonly BootcampWriteContext _writeContext = bootcampWriteContext;
        private readonly BootcampReadContext _readContext = bootcampReadContext;

        public async Task<List<UserModel>?> GetAllUserAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var result = await _readContext.User
                .AsNoTracking()
                .Where(u => u.IsActive)
                .Select(u => new UserModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email
                })
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return result ?? throw new DataException("No users found.");
        }

        public async Task BulkCreateUserAsync(List<UserModel> userModels, CancellationToken cancellationToken)
        {
            if (userModels == null || !userModels.Any())
            {
                throw new ArgumentException("User models cannot be null or empty.", nameof(userModels));
            }

            var userList = new List<User>();

            foreach (var userModel in userModels)
            {
                var user = new User
                {
                    UserName = userModel.UserName,
                    FirstName = userModel.FirstName,
                    LastName = userModel.LastName,
                    Email = userModel.Email,
                    PhoneNumber = userModel.PhoneNumber,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                userList.Add(user);
            }

            await _writeContext.User.AddRangeAsync(userList, cancellationToken);
            await _writeContext.SaveChangesAsync(cancellationToken);
        }
    }
}
