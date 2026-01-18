using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class MeetingsService : IMeetingService
    {
        private const string CrmCountriesUrl = "api/Countries";
        private const string PmMeetingsUrl = "api/Meetings";

        private readonly IPmApiService _pmApiService;
        private readonly ICrmApiService _crmApiService;
        private readonly ApplicationDbContext _dbContext;

        public MeetingsService(
            IPmApiService pmApiService,
            ApplicationDbContext dbContext,
            ICrmApiService crmApiService
        )
        {
            _pmApiService = pmApiService;
            _dbContext = dbContext;
            _crmApiService = crmApiService;
        }

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId)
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
                return ResultModel<IEnumerable<MeetingDto>>.Failure(
                    ErrorType.NotFound,
                    "Failed to retrieve Meetings for country."
                );
            if (meetingIds.Count == 0)
                return ResultModel<IEnumerable<MeetingDto>>.Success(Enumerable.Empty<MeetingDto>());

            var meetingsResult = await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"{PmMeetingsUrl}?{meetingIds.ToIdsQueryString()}"
            );
            if (!meetingsResult.IsSuccess)
                return ResultModel<IEnumerable<MeetingDto>>.Copy(meetingsResult);

            return ResultModel<IEnumerable<MeetingDto>>.Success(meetingsResult.Data);
        }

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetMeetingsInDepartment(
            DepartmentRequestModel department
        )
        {
            //haal alle people ids uit department
            var peopleIds = department.People?.Select(p => p.Id) ?? [];

            // haal uit de db alle attendees met peopleId in people
            var meetingAttendees = await _dbContext
                .MeetingAttendees.Where(a => peopleIds.Contains(a.PersonId))
                .ToListAsync();

            // haal alle meeting ids uit de attendees
            var meetingIds = meetingAttendees.Select(a => a.MeetingId);

            // spreek PmApiService aan met de meetingIds
            return await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"api/meetings?{meetingIds.ToIdsQueryString()}"
            );
        }
    }
}
