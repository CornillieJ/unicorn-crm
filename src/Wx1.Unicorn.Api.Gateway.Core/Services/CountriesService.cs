using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class CountriesService : ICountriesService
    {
        private const string CrmOrganisationsUrl = "api/organisations";
        private const string PmMeetingsUrl = "api/meetings";
        private const string PmProjectsUrl = "api/projects";
        private const string PmEventsUrl = "api/events";

        private readonly ICrmApiService _crmApiService;
        private readonly IPmApiService _pmApiService;
        private readonly ApplicationDbContext _dbContext;

        public CountriesService(
            ApplicationDbContext dbContext,
            ICrmApiService crmApiService,
            IPmApiService pmApiService
        )
        {
            _dbContext = dbContext;
            _crmApiService = crmApiService;
            _pmApiService = pmApiService;
        }

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId)
        {
            var meetingIds = await GetMeetingIdsForCountry(countryId);
            if (meetingIds == null)
                return ResultModel<IEnumerable<MeetingDto>>.Failure(
                    ErrorType.NotFound,
                    "Failed to retrieve organisations for country."
                );
            if (meetingIds.Count == 0)
                return ResultModel<IEnumerable<MeetingDto>>.Success(Enumerable.Empty<MeetingDto>());

            var meetingsResult = await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"{PmMeetingsUrl}{meetingIds.ToIdsQueryString()}"
            );
            if (!meetingsResult.IsSuccess)
                return ResultModel<IEnumerable<MeetingDto>>.Copy(meetingsResult);

            return ResultModel<IEnumerable<MeetingDto>>.Success(meetingsResult.Data);
        }

        public async Task<ResultModel<IEnumerable<ProjectDto>>> GetHostedProjects(Guid countryId)
        {
            var meetingIds = await GetMeetingIdsForCountry(countryId);
            if (meetingIds == null)
                return ResultModel<IEnumerable<ProjectDto>>.Failure(
                    ErrorType.NotFound,
                    "Failed to retrieve organisations for country."
                );
            if (meetingIds.Count == 0)
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var eventsResult = await _pmApiService.GetAsync<IEnumerable<EventDto>>(PmEventsUrl);
            if (!eventsResult.IsSuccess)
                return ResultModel<IEnumerable<ProjectDto>>.Copy(eventsResult);

            var events = eventsResult.Data ?? Enumerable.Empty<EventDto>();
            var hostedEvents = events
                .Where(e => e.Meetings != null && e.Meetings.Any(m => meetingIds.Contains(m.Id)))
                .ToList();
            if (hostedEvents.Count == 0)
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var projectIds = hostedEvents
                .Select(e => e.Project?.Id)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
                .ToList();
            if (projectIds.Count == 0)
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var projectsResult = await _pmApiService.GetAsync<IEnumerable<ProjectDto>>(
                $"{PmProjectsUrl}{projectIds.ToIdsQueryString()}"
            );
            if (!projectsResult.IsSuccess)
                return ResultModel<IEnumerable<ProjectDto>>.Copy(projectsResult);

            return ResultModel<IEnumerable<ProjectDto>>.Success(projectsResult.Data);
        }

        private async Task<List<Guid>> GetMeetingIdsForCountry(Guid countryId)
        {
            var orgsResult = await _crmApiService.GetAsync<IEnumerable<OrganisationDto>>(
                CrmOrganisationsUrl
            );
            if (!orgsResult.IsSuccess)
                return null;

            var orgIds = (orgsResult.Data ?? Enumerable.Empty<OrganisationDto>())
                .Where(o => o.Country?.Id == countryId)
                .Select(o => o.Id)
                .ToList();

            if (orgIds.Count == 0)
                return new List<Guid>();

            return _dbContext
                .MeetingHosts.Where(mh => orgIds.Contains(mh.OrganisationId))
                .Select(mh => mh.MeetingId)
                .Distinct()
                .ToList();
        }
    }
}
