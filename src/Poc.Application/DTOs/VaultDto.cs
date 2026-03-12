namespace Poc.Application.DTOs;

public class VaultDto
{
    public required string Title { get; init; }
    public required string PasswordEncrypted { get; init; }
    public DateOnly CreatedAt { get; init; }
    public DateOnly UpdatedAt { get; init; }
}