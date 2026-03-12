using Bogus;
using Poc.Domain.Entities;

namespace Poc.Infrastructure.Seed.Bogus.Generators;

public class DataSeed
{
    public static (List<User> Users, List<Vault> Vaults) GenerateUserData(int userCount = 5)
    {
        var userFakeData = new Faker<User>()
            .RuleFor(u => u.Id, _ => Guid.NewGuid())
            .RuleFor(u => u.Email, f => f.Internet.Email(f.Name.FirstName(), f.Name.LastName()))
            .RuleFor(u => u.Password, f => f.Internet.Password())
            .RuleFor(u => u.CreatedAt, f => f.Date.RecentDateOnly())
            .RuleFor(u => u.UpdatedAt, f => f.Date.RecentDateOnly())
            .Generate(userCount);

        var vaultFakeData = new Faker<Vault>()
            .RuleFor(v => v.Id, _ => Guid.NewGuid())
            .RuleFor(v => v.Title, f => f.Random.Word())
            .RuleFor(v => v.PasswordEncrypted, f => f.Random.Hash())
            .RuleFor(v => v.CreatedAt, f => f.Date.RecentDateOnly())
            .RuleFor(v => v.UpdatedAt, f => f.Date.RecentDateOnly());

        var vaults = userFakeData
            .SelectMany(u =>
            {
                var items = vaultFakeData.Generate(Random.Shared.Next(1, 4));
                foreach (var item in items)
                {
                    item.UserId = u.Id;
                }
                return items;
            })
            .ToList();

        return (userFakeData, vaults);
    }
}
