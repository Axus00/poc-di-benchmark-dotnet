namespace Poc.Application.DTOs;

public class UserDto
{
    public Guid Id { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
    public DateOnly CreatedAt { get; init; }
    public DateOnly UpdatedAt { get; init; }
}
