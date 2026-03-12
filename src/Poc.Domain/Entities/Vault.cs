namespace Poc.Domain.Entities;

public class Vault
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; init; }
    public required string PasswordEncrypted { get; init; }
    public DateOnly CreatedAt { get; init; }
    public DateOnly UpdatedAt { get; init; }
    
    public Guid? UserId { get; set; }
    public User? User { get; init; }
}
