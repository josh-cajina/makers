using Makers.Banking.Domain.Entities;

namespace Makers.Banking.Application.Infrastructure.Interfaces
{
    public interface IUserRepository : IDisposable
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(Guid id);
        Task AddAsync(User user);
    }
}
