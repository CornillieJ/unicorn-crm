using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Gateway.Core.Interfaces
{
    public interface ITokenService
    {
        public string Token { get; set; }
        public void ApplyTokenToHttpClient(HttpClient httpClient);
    }
}
