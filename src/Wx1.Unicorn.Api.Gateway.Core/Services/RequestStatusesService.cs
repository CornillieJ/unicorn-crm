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
    public class RequestStatusesService : IRequestStatusesService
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

        public RequestStatusesService(HttpClient httpClient, ITokenService tokenService)
        {
            httpClient.BaseAddress = new Uri("https://localhost:7259");
            HttpClient = httpClient;
            _tokenService = tokenService;
        }

        public async Task<ResultModel<T>> GetEventsByRequestStatusAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Events");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetProjectsByRequestStatusAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Projects");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetMeetingsByRequestStatusAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Meetings");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<T>();
            });
        }

        public async Task<ResultModel<T>> GetSessionsByRequestStatusAsync<T>(string url, object id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(HttpClient);

                url = url.Trim('/');
                var response = await HttpClient.GetAsync($"{url}/{id}/Sessions");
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
