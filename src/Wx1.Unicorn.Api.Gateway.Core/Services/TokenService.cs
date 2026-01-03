using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class TokenService : ITokenService
    {
        public string Token { get; set; }

        public void ApplyTokenToHttpClient(HttpClient httpClient)
        {
            if (!string.IsNullOrEmpty(Token))
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);
        }
    }
}
