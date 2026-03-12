using Poc.Domain.Entities;
using Poc.Infrastructure.Seed.Bogus.Generators;

namespace Poc.Infrastructure.Seed.Bogus;

public class UserSeedService : IUserSeedService
{
    private readonly List<User> _users = DataSeed.GenerateUserData().Users;
    private readonly object _lock = new();

    public IReadOnlyList<User> GetUsers()
    {
        lock (_lock)
        {
            return _users.ToList().AsReadOnly();
        }
    }

    public User? GetById(Guid id)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }

    public bool EmailExists(string email)
    {
        lock (_lock)
        {
            return _users.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Add(User user)
    {
        lock (_lock)
        {
            _users.Add(user);
        }
    }
}
