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

            var meetingsResult = await _pmApiService.GetAsync<IEnumerable<MeetingDto>>($"{PmMeetingsUrl}{meetingIds.ToIdsQueryString()}");          
            if (!meetingsResult.IsSuccess)
                return ResultModel<IEnumerable<MeetingDto>>.Copy(meetingsResult);

            return ResultModel<IEnumerable<MeetingDto>>.Success(meetingsResult.Data);

            return ResultModel<IEnumerable<MeetingDto>>.Success(hostedMeetings);

            return ResultModel<IEnumerable<MeetingDto>>.Success(hostedMeetings);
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

            var hostedEvents = eventsResult
                .Data.Where(e => e.Meetings.Any(m => meetingIds.Contains(m.Id)))
                .ToList();
            if (hostedEvents.Count == 0)
                return ResultModel<IEnumerable<ProjectDto>>.Success(Enumerable.Empty<ProjectDto>());

            var projectIds = hostedEvents
                .Select(e => e.Project?.Id)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
            var projectsResult = await _pmApiService.GetAsync<IEnumerable<ProjectDto>>($"{PmProjectsUrl}{projectIds.ToIdsQueryString()}");
            if (projectIds.Count == 0)
            var projectsResult = await _pmApiService.GetAsync<IEnumerable<ProjectDto>>(PmProjectsUrl);

            return ResultModel<IEnumerable<ProjectDto>>.Success(projectsResult.Data);
                .Where(p => projectIds.Contains(p.Id))
                .ToList();

            return ResultModel<IEnumerable<ProjectDto>>.Success(hostedProjects);
                .Where(p => projectIds.Contains(p.Id))
                .ToList();

            return ResultModel<IEnumerable<ProjectDto>>.Success(hostedProjects);
        }

        private async Task<List<Guid>> GetMeetingIdsForCountry(Guid countryId)
        {
            var orgsResult = await _crmApiService.GetAsync<IEnumerable<OrganisationDto>>(
                CrmOrganisationsUrl
            );
            if (!orgsResult.IsSuccess)
                return null;

            var orgIds = orgsResult
                .Data.Where(o => o.Country?.Id == countryId)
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
