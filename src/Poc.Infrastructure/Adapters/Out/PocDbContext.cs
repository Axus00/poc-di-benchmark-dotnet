using Microsoft.EntityFrameworkCore;
using Poc.Domain.Entities;

namespace Poc.Infrastructure.Adapters.Out;

public class PocDbContext(
    DbContextOptions<PocDbContext> options
) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Vault> VaultEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vault>()
                .HasOne<User>()
                .WithMany(u => u.VaultEntries)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.SetNull);
    }
}
