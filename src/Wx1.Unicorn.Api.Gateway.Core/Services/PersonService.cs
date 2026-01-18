using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPmApiService _pmApiService;
        private readonly ApplicationDbContext _dbContext;

        public PersonService(IPmApiService pmApiService, ApplicationDbContext dbContext)
        {
            _pmApiService = pmApiService;
            _dbContext = dbContext;
        }

        public async Task<ResultModel<IEnumerable<ProjectDto>>> GetProjectsByPersonId(Guid id)
        {
            var projectIdsResult = await ServiceHelper.TryAsync(async () =>
                await _dbContext
                    .PersonProjects.AsNoTracking()
                    .Where(pp => pp.PersonId == id)
                    .Select(pp => pp.ProjectId)
                    .Distinct()
                    .ToListAsync()
            );

            var projectIds = projectIdsResult.Data ?? [];

            if (projectIds.Count == 0)
                return ResultModel<IEnumerable<ProjectDto>>.Success([]);

            return await _pmApiService.GetAsync<IEnumerable<ProjectDto>>(
                $"api/projects/{projectIds.ToIdsQueryString()}"
            );
        }

        public async Task<ResultModel<IEnumerable<MeetingDto>>> GetMeetingsByPersonId(Guid personId)
        {
            var meetingIdsResult = await ServiceHelper.TryAsync(async () =>
                await _dbContext
                    .MeetingAttendees.AsNoTracking()
                    .Where(a => a.PersonId == personId)
                    .Select(a => a.MeetingId)
                    .Distinct()
                    .ToListAsync()
            );

            var meetingIds = meetingIdsResult.Data ?? [];

            if (meetingIds.Count == 0)
                return ResultModel<IEnumerable<MeetingDto>>.Success([]);

            return await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"api/meetings{meetingIds.ToIdsQueryString()}"
            );
        }

        public async Task<ResultModel<IEnumerable<EventDto>>> GetEventsByPersonId(Guid personId)
        {
            var meetingIdsResult = await ServiceHelper.TryAsync(async () =>
                await _dbContext
                    .MeetingAttendees.AsNoTracking()
                    .Where(a => a.PersonId == personId)
                    .Select(a => a.MeetingId)
                    .Distinct()
                    .ToListAsync()
            );

            var meetingIds = meetingIdsResult.Data ?? [];
            if (meetingIds.Count == 0)
                return ResultModel<IEnumerable<EventDto>>.Success([]);

            var meetingsResult = await _pmApiService.GetAsync<IEnumerable<MeetingDto>>(
                $"api/meetings{meetingIds.ToIdsQueryString()}"
            );

            var events = (meetingsResult.Data ?? [])
                .Select(m => m.Event)
                .Where(e => e is not null)
                .GroupBy(e => e!.Id)
                .Select(g => g.First()!)
                .ToList();

            return ResultModel<IEnumerable<EventDto>>.Success(events);
        }
    }
}
