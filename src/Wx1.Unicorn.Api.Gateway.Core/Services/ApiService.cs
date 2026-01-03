using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class ApiService : IApiService
    {
        protected readonly HttpClient HttpClient;
        private readonly ITokenService _tokenService;
        private readonly ErrorHandlingService _errorHandlingService;

        public void SetToken(string token)
        {
            _tokenService.Token = token;
            HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token ?? string.Empty);
        }

        public ApiService(HttpClient httpClient, ITokenService tokenService, ErrorHandlingService errorHandlingService)
        {
            HttpClient = httpClient;
            _tokenService = tokenService;
            _errorHandlingService = errorHandlingService;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }
        /// <summary>
        /// Wrap this in a try catch when calling, handle the exception yourself
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<T?> GetWithoutErrorHandlingAsync<T>(string url)
        {
            _tokenService.ApplyTokenToHttpClient(HttpClient);

            url = url.Trim('/');
            var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> GetAsync<T>(string url, object id)
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }
        public async Task<T?> PostAsync<T>(string url, object data)
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.PostAsJsonAsync(url, data);
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }
        public async Task<T?> PostWithFileAsync<T>(string url, object data, Stream stream, string objectName = "mapDto", string fileParamName = "image")
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {

                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');

                var content = new MultipartFormDataContent();

                content.AddObjectAsFormFields(data, objectName);
                content.Add(new StreamContent(stream), fileParamName, "file.png");

                var response = await HttpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);

                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        /// <summary>
        /// aWrap this in a try catch when calling, handle the exception yourself
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<T?> PostWithoutErrorHandlingAsync<T>(string url, object data)
        {
            _tokenService.ApplyTokenToHttpClient(HttpClient);

            url = url.Trim('/');
            var response = await HttpClient.PostAsJsonAsync(url, data);
            if (!response.IsSuccessStatusCode)
                await HandleErrorResponse(response);
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PutAsync<T>(string url, object data)
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.PutAsJsonAsync(url, data);
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }
        public async Task<T?> PutWithFileAsync<T>(string url, object data, Stream stream, string objectName = "mapDto", string fileParamName = "image")
        {
            return await _errorHandlingService.TryExecuteAsync(async () => {

                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');

                var content = new MultipartFormDataContent();

                content.AddObjectAsFormFields(data, objectName);
                content.Add(new StreamContent(stream), fileParamName, "file.png");

                var response = await HttpClient.PutAsync(url, content);

                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);

                return await response.Content.ReadFromJsonAsync<T>();
            });
        }
        public async Task DeleteAsync(string url, object id)
        {
            await _errorHandlingService.TryExecuteAsync(async () => {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.DeleteAsync($"{url}/{id}");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
            });
        }
        private async Task HandleErrorResponse(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            throw response.StatusCode switch
            {
                HttpStatusCode.NotFound => new ApiException(content ?? "Resource not found",
                response.StatusCode),
                HttpStatusCode.Unauthorized => new ApiException("Authentication required", response.StatusCode),
                HttpStatusCode.Forbidden => new ApiException("Insufficient permissions", response.StatusCode),
                HttpStatusCode.BadRequest => new ApiException("Bad Request", response.StatusCode),
                HttpStatusCode.TooManyRequests => new ApiException(content ?? "Rate limit exceeded. Please try again later", response.StatusCode),
                HttpStatusCode.InternalServerError => new ApiException(content ?? "Server error occurred",
                response.StatusCode),
                _ => new ApiException($"HTTP {response.StatusCode}: {content}", response.StatusCode)
            };
        }
    }
}
