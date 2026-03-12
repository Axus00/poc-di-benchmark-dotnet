using Poc.Application.Abstractions;
using Poc.Application.DTOs;
using Poc.Domain;

namespace Poc.Application.Services.User;

public class UserService(
    IUserRepository repository
) : IUserService
{
    public async Task<Result<IReadOnlyList<UserDto>>> GetUsersAsync()
    {
        return await repository.GetUsers();
    }

    public async Task<Result<UserDto>> GetUserAsync(Guid id)
    {
        return await repository.GetUserById(id: id);
    }

    public async Task<Result<UserDto>> CreateUserAsync(UserDto userDto)
    {
        return await repository.CreateUserAsync(userDto: userDto);
    }
}
