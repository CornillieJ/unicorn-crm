using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Core.Exceptions;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces
{
    public class ServiceService : IServiceService
    {
        protected readonly HttpClient _httpClient;
        private readonly ITokenService _tokenService;

        public ServiceService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:5043/");
            _tokenService = tokenService;
        }

        public async Task<ResultModel<IEnumerable<ServiceDto>>> GetByAmenityId(Guid id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var response = await _httpClient.GetAsync($"api/services/{id}/Amenities");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);

                return await response.Content.ReadFromJsonAsync<IEnumerable<ServiceDto>>();
            });
        }

        public async Task<ResultModel<IEnumerable<ServiceDto>>> GetByAmenityIds(
            IEnumerable<Guid> amenityIds
        )
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var queryString = amenityIds.Select(id => new KeyValuePair<string, string?>(
                    "amenityIds",
                    id.ToString()
                ));
                var url = QueryHelpers.AddQueryString("api/services/by-amenities", queryString);

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);

                return await response.Content.ReadFromJsonAsync<IEnumerable<ServiceDto>>();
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
