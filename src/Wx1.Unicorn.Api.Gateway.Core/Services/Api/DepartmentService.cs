using System.Net.Http.Json;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Core.Exceptions;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Helpers;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenService _tokenService;

        public DepartmentService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:5043/");
            _tokenService = tokenService;
        }

        public async Task<ResultModel<IEnumerable<PersonDto>>> GetPeopleWithDepartment(Guid id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var response = await _httpClient.GetAsync($"api/departments/{id}/People");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<IEnumerable<PersonDto>>();
            });
        }

        public async Task<
            ResultModel<IEnumerable<PointOfContactDto>>
        > GetPointsOfContactWithDepartment(Guid id)
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var response = await _httpClient.GetAsync($"api/departments/{id}/People");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<IEnumerable<PointOfContactDto>>();
            });
        }

        public async Task<ResultModel<IEnumerable<LicensePlateDto>>> GetLicensePlatesWithDepartment(
            Guid id
        )
        {
            return await ErrorHandlingService.TryAsync(async () =>
            {
                _tokenService.ApplyTokenToHttpClient(_httpClient);

                var response = await _httpClient.GetAsync($"api/departments/{id}/People");
                if (!response.IsSuccessStatusCode)
                    await HandleErrorResponse(response);
                return await response.Content.ReadFromJsonAsync<IEnumerable<LicensePlateDto>>();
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
