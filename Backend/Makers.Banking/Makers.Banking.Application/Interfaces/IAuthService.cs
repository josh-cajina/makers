using Makers.Banking.Domain.Entities;

namespace Makers.Banking.Application.Interfaces
{
    public interface IAuthService : IDisposable
    {
        Task<User> RegisterAsync(string username, string password);
        Task<User?> ValidateUserCredentialsAsync(string username, string password);
    }
}
