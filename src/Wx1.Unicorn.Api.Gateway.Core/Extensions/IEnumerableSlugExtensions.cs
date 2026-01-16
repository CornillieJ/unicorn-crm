namespace Wx1.Unicorn.Api.Gateway.Core.Extensions
{
    public static class IEnumerableSlugExtensions
    {
        public static string ToIdsQueryString(
            this IEnumerable<Guid> ids,
            string parameterName = "ids"
        )
        {
            var guids = ids as Guid[] ?? ids.ToArray();

            if (guids.Length == 0)
                return string.Empty;

            var queryParts = guids.Select(g => $"{parameterName}={g}");
            var queryString = string.Join("&", queryParts);
            return $"?{queryString}";
        }
    }
}
