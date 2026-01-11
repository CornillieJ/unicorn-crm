using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public interface ICrmApiService
    {
        Task<ResultModel<T>> GetAsync<T>(string url);
        Task<ResultModel<T?>> GetAsync<T>(string url, object id);
        Task<ResultModel<T>> PostAsync<T>(string url, object data);
        Task<ResultModel<T?>> PutAsync<T>(string url, object data);
        Task<ResultModel<bool>> DeleteAsync(string url, object id);
        void SetToken(string token);
    }
}
