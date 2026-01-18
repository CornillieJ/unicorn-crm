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
    public class ProjectsService : IProjectsService
    {
        private const string PmProjectsUrl = "api/Projects";
        private const string PmEventsUrl = "api/Events";
        private const string CrmCountriesUrl = "api/Countries";

        private readonly IPmApiService _pmApiService;
        private readonly ICrmApiService _crmApiService;
        private readonly ApplicationDbContext _dbContext;

        public ProjectsService(
            IPmApiService pmApiService,
            ICrmApiService crmApiService,
            ApplicationDbContext dbContext
        )
        {
            _pmApiService = pmApiService;
            _crmApiService = crmApiService;
            _dbContext = dbContext;
        }

        public async Task<ResultModel<IEnumerable<ProjectDto>>> GetProjectsByCountryId(
            Guid countryId
        )
        {
            var orgsResult = await _crmApiService.GetAsync<IEnumerable<OrganisationDto>>(
                $"{CrmCountriesUrl}/{countryId}/Organisations"
            );
            if (!orgsResult.IsSuccess)
                return null;

            var orgIds = (orgsResult.Data ?? Enumerable.Empty<OrganisationDto>())
                .Select(o => o.Id)
                .ToList();

            var meetingIds = _dbContext
                .MeetingHosts.Where(mh => orgIds.Contains(mh.OrganisationId))
                .Select(mh => mh.MeetingId)
                .Distinct()
                .ToList();
            if (meetingIds == null)
                return ResultModel<IEnumerable<ProjectDto>>.Failure(
                    ErrorType.NotFound,
                    "Failed to retrieve Projects for country."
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
                $"{PmProjectsUrl}?{projectIds.ToIdsQueryString()}"
            );
            if (!projectsResult.IsSuccess)
                return ResultModel<IEnumerable<ProjectDto>>.Copy(projectsResult);

            return ResultModel<IEnumerable<ProjectDto>>.Success(projectsResult.Data);
        }
    }
}
