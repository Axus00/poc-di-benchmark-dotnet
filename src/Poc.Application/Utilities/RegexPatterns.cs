using Microsoft.Extensions.Configuration;
using Poc.Application.Common.Constants;

namespace Poc.Application.Utilities;

public class RegexPatterns : IRegexPatterns
{
    public string GetEmailRegex(IConfiguration configuration)
    {
        return Environment.GetEnvironmentVariable("Common:Regex:EmailRegex")
            ?? configuration["Common:Regex:EmailRegex"] ?? RegexPatternConstants.EmailRegex;
    }

    public string GetPasswordRegex(IConfiguration configuration)
    {
        return Environment.GetEnvironmentVariable("Common:Regex:PasswordRegex")
            ?? configuration["Common:Regex:PasswordRegex"] ?? RegexPatternConstants.PasswordRegex;
    }
}