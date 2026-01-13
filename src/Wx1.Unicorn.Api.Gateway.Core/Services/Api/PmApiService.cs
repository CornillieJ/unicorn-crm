using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class PmApiService : ApiService
    {
        public PmApiService(HttpClient httpClient, ITokenService tokenService) : base(httpClient, tokenService)
        {
        }
    }
}
