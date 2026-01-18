using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class PeopleService : IPeopleService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ICrmApiService _crmApiService;

        public PeopleService(ApplicationDbContext dbContext, ICrmApiService crmApiService)
        {
            _dbContext = dbContext;
            _crmApiService = crmApiService;
        }

        public async Task<ResultModel<IEnumerable<PersonDto>>> GetPeopleWithEvent(
            EventRequestModel eventRequestModel
        )
        {
            var meetingIds = eventRequestModel.Meetings?.Select(p => p.Id) ?? [];

            var meetingAttendees = await _dbContext
                .MeetingAttendees.Where(a => meetingIds.Contains(a.MeetingId))
                .ToListAsync();

            var peopleIds = meetingAttendees.Select(a => a.PersonId).Distinct();
            if (!peopleIds.Any())
                return ResultModel<IEnumerable<PersonDto>>.Success(Enumerable.Empty<PersonDto>());

            return await _crmApiService.GetAsync<IEnumerable<PersonDto>>(
                $"api/people/{peopleIds.ToIdsQueryString("peopleIds")}"
            );
        }
    }
}
