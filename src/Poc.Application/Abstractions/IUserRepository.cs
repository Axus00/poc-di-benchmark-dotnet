using Poc.Application.DTOs;
using Poc.Domain;

namespace Poc.Application.Abstractions;

public interface IUserRepository
{
    public Task<Result<IReadOnlyList<UserDto>>> GetUsers();
    public Task<Result<UserDto>> GetUserById(Guid id);
    public Task<Result<UserDto>> CreateUserAsync(UserDto userDto);
}
