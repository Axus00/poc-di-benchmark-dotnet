using Poc.Application.DTOs;
using Poc.Domain.Entities;

namespace Poc.Application.Common.Mappings;

public static class UserMapping
{
    public static User MapToEntity(this UserDto dto)
    {
        return new User
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            Email = dto.Email,
            Password = dto.Password,
            CreatedAt = dto.CreatedAt == default ? DateOnly.FromDateTime(DateTime.UtcNow) : dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt == default ? DateOnly.FromDateTime(DateTime.UtcNow) : dto.UpdatedAt,
        };
    }

    public static UserDto MapToDto(this User entity)
    {
        return new UserDto
        {
            Id = entity.Id,
            Email = entity.Email,
            Password = entity.Password,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
