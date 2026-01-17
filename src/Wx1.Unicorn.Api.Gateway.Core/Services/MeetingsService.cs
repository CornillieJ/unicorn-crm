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
        private readonly IPmApiService _pmApiService;
        private readonly ApplicationDbContext _dbContext;

        public MeetingsService(IPmApiService pmApiService, ApplicationDbContext dbContext)
        {
            _pmApiService = pmApiService;
            _dbContext = dbContext;
        }

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetMeetingsInDepartment(
            DepartmentRequestModel department
        )
        {
            var peopleIds = department.People?.Select(p => p.Id) ?? [];

            var meetingAttendees = await _dbContext
                .MeetingAttendees.Where(a => peopleIds.Contains(a.PersonId))
                .ToListAsync();

            var meetingIds = meetingAttendees.Select(a => a.MeetingId);

            return await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"api/meetings/{meetingIds.ToIdsQueryString()}"
            );
        }
    }
}
