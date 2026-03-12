using Poc.Application.DTOs;
using Poc.Domain;

namespace Poc.Application.Services.User;

public interface IUserService
{
    public Task<Result<IReadOnlyList<UserDto>>> GetUsersAsync();
    public Task<Result<UserDto>> GetUserAsync(Guid id);
    public Task<Result<UserDto>> CreateUserAsync(UserDto userDto);
}
