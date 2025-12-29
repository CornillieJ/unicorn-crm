using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Gateway.Core.Interfaces
{
    public interface IApiService
    {
        Task<T?> GetAsync<T>(string url);
        Task<T?> GetWithoutErrorHandlingAsync<T>(string url);
        Task<T?> GetAsync<T>(string url, object id);
        Task<T?> PutAsync<T>(string url, object data);
        Task<T?> PostAsync<T>(string url, object data);
        Task<T?> PostWithoutErrorHandlingAsync<T>(string url, object data);
        Task<bool> DeleteAsync(string url, object id);
    }
}
