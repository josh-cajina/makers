using Makers.Banking.Application.Infrastructure.Interfaces;
using Makers.Banking.Application.Interfaces;
using Makers.Banking.Domain.Entities;

namespace Makers.Banking.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;

        public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<User> RegisterAsync(string username, string password)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                PasswordHash = hash,
                Role = "User"
            };
            await _userRepo.AddAsync(user);
            return user;
        }

        public async Task<User?> ValidateUserCredentialsAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user is null) return null;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
        }

        public void Dispose()
        {
            _userRepo?.Dispose();
        }
    }
}
