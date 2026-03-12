using Poc.Domain.Entities;

namespace Poc.Infrastructure.Seed.Bogus;

public interface IUserSeedService
{
    IReadOnlyList<User> GetUsers();
    User? GetById(Guid id);
    bool EmailExists(string email);
    void Add(User user);
}
