using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Exceptions;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class PeopleDocumentsService : IPeopleDocumentsService
    {
        protected readonly HttpClient HttpClient;
        private readonly ITokenService _tokenService;

        public void SetToken(string token)
        {
            _tokenService.Token = token;
            HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                token ?? string.Empty
            );
        }

        public PeopleDocumentsService(HttpClient httpClient, ITokenService tokenService)
        {
            httpClient.BaseAddress = new Uri("https://localhost:7127/swagger/index.html");
            HttpClient = httpClient;
            _tokenService = tokenService;
        }
        public async Task<ResultModel<T>> DownloadDocumentAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Download");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetDocumentsByTypesAsync<T>(string url, object ids)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/by-types");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetPersonRelatedToDocumentAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Person");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetTypeOfDocumentAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Type");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        private static async Task HandleErrorResponse(HttpResponseMessage response)
        {
            var content = await response.Content?.ReadAsStringAsync();
            throw new ApiException(
                content ?? "Unknown error occurred",
                response.StatusCode.ToErrorType()
            );
        }
    }
}
