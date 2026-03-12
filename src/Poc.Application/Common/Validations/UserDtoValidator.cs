using FluentValidation;
using Microsoft.Extensions.Configuration;
using Poc.Application.Common.Constants;
using Poc.Application.DTOs;
using Poc.Application.Utilities;

namespace Poc.Application.Common.Validations;

public class UserDtoValidator : AbstractValidator<UserDto>
{
    public UserDtoValidator(IConfiguration configuration, IRegexPatterns regexPatterns)
    {
        var emailRegex = regexPatterns.GetEmailRegex(configuration);
        var passwordRegex = regexPatterns.GetPasswordRegex(configuration);

        RuleFor(u => u.Email)
            .Cascade(CascadeMode.Continue)
            .NotEmpty()
            .WithMessage(MessageConstants.MissingParameter)
            .Matches(emailRegex)
            .WithMessage(MessageConstants.InvalidInputData);

        RuleFor(u => u.Password)
            .Cascade(CascadeMode.Continue)
            .NotEmpty()
            .WithMessage(MessageConstants.MissingParameter)
            .Matches(passwordRegex)
            .WithMessage(MessageConstants.InvalidInputData);
    }
}
