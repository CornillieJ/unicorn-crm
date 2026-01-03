using System.Net.Http;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

public interface ITokenService
{
    string Token { get; set; }
    void ApplyTokenToHttpClient(HttpClient httpClient);
}
