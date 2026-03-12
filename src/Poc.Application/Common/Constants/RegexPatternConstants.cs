namespace Poc.Application.Common.Constants;

public class RegexPatternConstants
{
    public const string EmailRegex = "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$";
    public const string PasswordRegex = "^(?=.*[A-Za-z])(?=.*\\d).{8,}$";
}
