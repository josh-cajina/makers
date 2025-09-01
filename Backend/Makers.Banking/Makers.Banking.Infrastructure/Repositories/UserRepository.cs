using Makers.Banking.Application.Infrastructure.Interfaces;
using Makers.Banking.Domain.Entities;
using Makers.Banking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Makers.Banking.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LoanDbContext _db;
        public UserRepository(LoanDbContext db) => _db = db;

        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public Task<User?> GetByIdAsync(Guid id) =>
            _db.Users.Include(user => user.Loans).FirstOrDefaultAsync(u => u.Id == id);

        public Task<User?> GetByUsernameAsync(string username) =>
            _db.Users.Include(user => user.Loans).FirstOrDefaultAsync(u => u.Username == username);

        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}
