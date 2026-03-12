using BenchmarkDotNet.Attributes;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Poc.Api.Common;
using Poc.Application.DTOs;
using Poc.Application.Services.User;

namespace Poc.Api.Controllers.Users;

[ApiController]
[Route($"{ControllerConstants.ControllerVersion}/{ControllerConstants.ControllerName}")]
public class UsersController(
    IUserService userService,
    IValidator<UserDto> validator
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var result = await userService.GetUsersAsync();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        var result = await userService.GetUserAsync(id);
        if (!result.IsSuccess)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
    {
        var validationResult = await validator.ValidateAsync(userDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToArray();
            return BadRequest(new { Errors = errors });
        }

        var result = await userService.CreateUserAsync(userDto);
        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetUser), new { id = result.Data!.Id }, result);
    }
}
