using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class MeetingsService : IMeetingService
    {
        private readonly ICrmApiService _crmApiService;
        private readonly IPmApiService _pmApiService;
        private readonly ApplicationDbContext _dbContext;

        public MeetingsService(ICrmApiService crmApiService, ApplicationDbContext dbContext)
        {
            _crmApiService = crmApiService;
            _dbContext = dbContext;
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
                $"meetings/{meetingIds.ToIdsQueryString()}"
            );
        }
    }
}
