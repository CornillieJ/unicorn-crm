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
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class CountriesService : ICountriesService
    {
        private const string CrmCountriesUrl = "api/Crm/Countries";
        private const string CrmOrganisationsUrl = "api/crm/organisations";
        private const string PmMeetingsUrl = "api/pm/meetings";
        private const string PmProjectsUrl = "api/pm/projects";
        private const string PmEventsUrl = "api/pm/events";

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

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId)
        {
            var meetingIds = await GetMeetingIdsForCountry(countryId);
            if (meetingIds == null)
                return ResultModel<IEnumerable<MeetingDto>>.Failure(ErrorType.NotFound, "Failed to retrieve organisations for country.");
            if (!meetingIds.Any())
                return ResultModel<IEnumerable<MeetingDto>>.Success(Enumerable.Empty<MeetingDto>());

            //For simplicity, we fetch all meetings and filter them here. for future maybe implement get ids in Pm API
            var meetingsResult = await _apiService.GetAsync<IEnumerable<MeetingDto>>(PmMeetingsUrl);           
            if (!meetingsResult.IsSuccess)
                return ResultModel<IEnumerable<MeetingDto>>.Copy(meetingsResult);

            var hostedMeetings = meetingsResult.Data
                .Where(m => meetingIds.Contains(m.Id))
                .ToList();

            return ResultModel<IEnumerable<MeetingDto>>.Success(hostedMeetings);
        }

        public async Task<ResultModel<IEnumerable<ProjectDto>>> GetHostedProjects(Guid countryId)
        {
            var meetingIds = await GetMeetingIdsForCountry(countryId);
            if (meetingIds == null)
                return ResultModel<IEnumerable<ProjectDto>>.Failure(ErrorType.NotFound, "Failed to retrieve organisations for country.");
            if (!meetingIds.Any())
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var eventsResult = await _apiService.GetAsync<IEnumerable<EventDto>>(PmEventsUrl);
            if (!eventsResult.IsSuccess)
                return ResultModel<IEnumerable<ProjectDto>>.Copy(eventsResult);

            var hostedEvents = eventsResult.Data.Where(e => e.Meetings.Any(m => meetingIds.Contains(m.Id))).ToList();
            if (!hostedEvents.Any())
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var projectIds = hostedEvents
                .Select(e => e.Project?.Id ?? Guid.Empty)
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();
            if (!projectIds.Any())
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var projectsResult = await _apiService.GetAsync<IEnumerable<ProjectDto>>(PmProjectsUrl);
            if (!projectsResult.IsSuccess)
                return ResultModel<IEnumerable<ProjectDto>>.Copy(projectsResult);

            var hostedProjects = projectsResult.Data
                .Where(p => projectIds.Contains(p.Id))
                .ToList();

            return ResultModel<IEnumerable<ProjectDto>>.Success(hostedProjects);
        }

        private async Task<List<Guid>> GetMeetingIdsForCountry(Guid countryId)
        {
            var orgsResult = await _apiService.GetAsync<IEnumerable<OrganisationDto>>(CrmOrganisationsUrl);
            if (!orgsResult.IsSuccess)
                return null;

            var orgIds = orgsResult.Data
                .Where(o => o.Country.Id == countryId)
                .Select(o => o.Id)
                .ToList();

            if (!orgIds.Any())
                return new List<Guid>();

            var meetingIds = _dbContext.MeetingHosts
                .Where(mh => orgIds.Contains(mh.OrganisationId))
                .Select(mh => mh.MeetingId)
                .Distinct()
                .ToList();

            return meetingIds;
        }
    }
}
