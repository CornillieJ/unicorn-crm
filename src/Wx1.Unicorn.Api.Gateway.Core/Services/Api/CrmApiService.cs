using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class CrmApiService : ApiService
    {
        public CrmApiService(HttpClient httpClient, ITokenService tokenService)
            : base(httpClient, tokenService) { }
    }
}
