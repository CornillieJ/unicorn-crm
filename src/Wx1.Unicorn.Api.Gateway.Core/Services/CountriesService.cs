using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class CountriesService : ICountriesService
    {
        private const string CrmCountriesUrl = "api/Crm/Countries";
        private const string CrmOrganisationsUrl = "api/crm/organisations";
        private const string PmMeetingsUrl = "api/pm/meetings";
        private const string PmProjectsUrl = "api/pm/projects";

        private readonly IApiService _apiService;
        private readonly ApplicationDbContext _dbContext;

        public CountriesService(IApiService apiService, ApplicationDbContext dbContext)
        {
            _apiService = apiService;
            _dbContext = dbContext;
        }

        public Task<ResultModel<IEnumerable<CountryDto>>> GetAllAsync()
            => _apiService.GetAsync<IEnumerable<CountryDto>>(CrmCountriesUrl);

        public Task<ResultModel<CountryDto>> GetByIdAsync(Guid id)
            => _apiService.GetAsync<CountryDto>(CrmCountriesUrl, id);

        public Task<ResultModel<CountryDto>> CreateAsync(CountryDto dto)
            => _apiService.PostAsync<CountryDto>(CrmCountriesUrl, dto);

        public Task<ResultModel<CountryDto>> UpdateAsync(Guid id, CountryDto dto)
            => _apiService.PutAsync<CountryDto>($"{CrmCountriesUrl}/{id}", dto);

        public Task<ResultModel<bool>> DeleteAsync(Guid id)
            => _apiService.DeleteAsync(CrmCountriesUrl, id);
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<IEnumerable<CountryDto>>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<CountryDto>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId)
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<IEnumerable<ProjectDto>>> GetHostedProjects(Guid countryId)
        {
            throw new NotImplementedException();
        }

        public Task<ResultModel<CountryDto>> UpdateAsync(Guid id, CountryDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
