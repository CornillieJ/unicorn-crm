using System.Net.Http.Headers;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api;

public class TokenService : ITokenService
{
    public string Token { get; set; }

    public void ApplyTokenToHttpClient(HttpClient httpClient)
    {
        if (!string.IsNullOrEmpty(Token))
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                Token
            );
    }
}
