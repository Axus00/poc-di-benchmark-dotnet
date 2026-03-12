using Microsoft.Extensions.Configuration;

namespace Poc.Application.Utilities;

public interface IRegexPatterns
{
    public string GetEmailRegex(IConfiguration configuration);
    public string GetPasswordRegex(IConfiguration configuration);
}