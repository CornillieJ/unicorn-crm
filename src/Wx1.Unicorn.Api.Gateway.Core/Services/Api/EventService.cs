using System.Net.Http.Json;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Exceptions;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Helpers;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class EventService : IEventService
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenService _tokenService;

        public EventService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:5085/");
            _tokenService = tokenService;
        }

        public async Task<ResultModel<ProjectDto>> GetProjectByEventId(Guid id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var response = await _httpClient.GetAsync($"api/events/{id}/project");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);

                return await response.Content.ReadFromJsonAsync<ProjectDto>();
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
