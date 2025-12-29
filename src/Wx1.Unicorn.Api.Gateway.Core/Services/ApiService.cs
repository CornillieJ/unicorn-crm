using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpclient;
        public ApiService(string url)
        {
            _httpclient = new HttpClient();
            _httpclient.BaseAddress = new Uri(url);
        }
        public async Task<T> GetAllAsync<T>(string url)
        {
            var result = await _httpclient.GetFromJsonAsync<T>(url);
            return result;
        }
        public Task<T> GetAsync<T>(string url) => throw new NotImplementedException();
        public Task<T> GetWithoutErrorHandlingAsync<T>(string url) => throw new NotImplementedException();
        public Task<T> GetAsync<T>(string url, object id) => throw new NotImplementedException();
        public Task<T> PutAsync<T>(string url, object data) => throw new NotImplementedException();
        public Task<T> PostAsync<T>(string url, object data) => throw new NotImplementedException();
        public Task<T> PostWithoutErrorHandlingAsync<T>(string url, object data) => throw new NotImplementedException();
        public Task<bool> DeleteAsync(string url, object id) => throw new NotImplementedException();
    }
}
