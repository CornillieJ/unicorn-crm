namespace Wx1.Unicorn.Blazor.Services.Api.Interfaces;

public interface ITokenService
{
    string Token { get; set; }
    void ApplyTokenToHttpClient(HttpClient httpClient);
}
