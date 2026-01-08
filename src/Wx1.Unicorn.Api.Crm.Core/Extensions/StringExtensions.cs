namespace Wx1.Unicorn.Api.Crm.Core.Extensions;

public static class StringExtensions
{
    public static bool IsLongerThan(this string str, int length) => str?.Trim().Length > length;

    public static bool IsShorterThan(this string str, int length) => str?.Trim().Length < length;
}
