using Poc.Application.Abstractions;
using Poc.Application.Common.Constants;
using Poc.Application.Common.Mappings;
using Poc.Application.DTOs;
using Poc.Domain;
using Poc.Domain.Entities;
using Poc.Infrastructure.Seed.Bogus;

namespace Poc.Infrastructure.Repository;

public class UserRepository(
    IUserSeedService userSeedService
) : IUserRepository
{
    public Task<Result<IReadOnlyList<UserDto>>> GetUsers()
    {
        var userDtos = userSeedService
            .GetUsers()
            .Select(u => u.MapToDto())
            .ToList()
            .AsReadOnly();

        return Task.FromResult(Result<IReadOnlyList<UserDto>>.Success(userDtos));
    }

    public Task<Result<UserDto>> GetUserById(Guid id)
    {
        var user = userSeedService.GetById(id);
        if (user is null)
        {
            return Task.FromResult(Result<UserDto>.Failure(
                MessageConstants.ExecuteDbError,
                string.Format(MessageConstants.UserNotFoundById, id)));
        }

        return Task.FromResult(Result<UserDto>.Success(user.MapToDto()));
    }

    public Task<Result<UserDto>> CreateUserAsync(UserDto userDto)
    {
        var duplicatedEmail = userSeedService.EmailExists(userDto.Email);
        if (duplicatedEmail)
        {
            return Task.FromResult(Result<UserDto>.Failure(
                MessageConstants.InvalidInputData,
                string.Format(MessageConstants.UserEmailAlreadyExists, userDto.Email)));
        }

        var now = DateOnly.FromDateTime(DateTime.UtcNow);
        var entity = new User
        {
            Id = userDto.Id == Guid.Empty ? Guid.NewGuid() : userDto.Id,
            Email = userDto.Email,
            Password = userDto.Password,
            CreatedAt = now,
            UpdatedAt = now
        };
        userSeedService.Add(entity);

        return Task.FromResult(Result<UserDto>.Success(entity.MapToDto(), MessageConstants.UserCreatedSuccessfully));
    }
}
