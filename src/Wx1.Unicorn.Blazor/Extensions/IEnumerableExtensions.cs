namespace Wx1.Unicorn.Blazor.Extensions;

public static class IEnumerableExtensions
{
    public static string ToQueryListString(this IEnumerable<Guid> ids, string parameterName = "ids")
    {
        var queryList = string.Join($"&{parameterName}=", ids);
        return $"{parameterName}={queryList}";
    }
}
