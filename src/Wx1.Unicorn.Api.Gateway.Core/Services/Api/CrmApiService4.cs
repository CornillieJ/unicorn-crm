using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class CrmApiService4 : ApiService
    {
        public CrmApiService4(HttpClient httpClient, ITokenService tokenService) : base(httpClient, tokenService)
        {
        }
    }
}
