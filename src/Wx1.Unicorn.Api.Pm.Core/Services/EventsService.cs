using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services
{
    public class EventsService : BaseService<Event>, IEventsService
    {
        private readonly ApplicationDbContext _dbContext;

        public EventsService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.Events)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<Event> IncludeProperties(IQueryable<Event> dbSet)
        {
            return dbSet.Include(e => e.Project).Include(e => e.Meetings).AsSplitQuery();
        }

        public async Task<ResultModel<Event>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not EventCreateRequestModel createRequestModel)
                return ResultModel<Event>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Event>.Failure(ErrorType.Conflict, "Amenity already exists");

            return await ServiceHelper.TryAsync<Event>(async () =>
            {
                List<Meeting> meetings = new List<Meeting>();

                meetings =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Meetings,
                        createRequestModel.MeetingIds
                    ) ?? meetings;

                var project = await GetRelatedEntityByIdAsync(
                    _dbContext.Projects,
                    createRequestModel.ProjectId
                );

                var event_ = new Event()
                {
                    Name = createRequestModel.Name?.Trim(),
                    Description = createRequestModel.Description?.Trim(),
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Project = project,
                    Meetings = meetings,
                    ProjectId = project.Id,
                };

                var entry = await _dbContext.Events.AddAsync(event_);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<Event>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not EventUpdateRequestModel updateRequestModel)
                return ResultModel<Event>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Event>.Failure(ErrorType.Conflict, "Event already exists");

            return await ServiceHelper.TryAsync<Event>(async () =>
            {
                List<Meeting> meetings = new List<Meeting>();

                meetings =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Meetings,
                        updateRequestModel.MeetingIds
                    ) ?? meetings;

                var project = await GetRelatedEntityByIdAsync(
                    _dbContext.Projects,
                    updateRequestModel.ProjectId
                );

                //get the entity
                var event_ = await _dbContext
                    .Events.Include(x => x.Meetings)
                    .Include(x => x.Project)
                    .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);

                if (event_ == null)
                    throw new KeyNotFoundException();

                //overwrite properties
                event_.Name = updateRequestModel.Name?.Trim() ?? event_.Name;
                event_.Description = updateRequestModel.Description?.Trim() ?? event_.Description;
                event_.StartDate = updateRequestModel.StartDate;
                event_.EndDate = updateRequestModel.EndDate;
                event_.Project = project;
                event_.ProjectId = updateRequestModel.ProjectId;
                if (meetings is not null)
                {
                    event_.Meetings?.Clear();
                    event_.Meetings = meetings;
                }
                event_.UpdatedAt = DateTime.UtcNow;

                //update in db
                var entry = _dbContext.Events.Update(event_);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        private bool DoesEntityAlreadyExist(EventCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim() ?? string.Empty;

            if (requestModel is EventUpdateRequestModel updateRequestModel)
                return _dbContext.Events.Any(x =>
                    x.Name == updateRequestModel.Name.Trim() && x.Id != updateRequestModel.Id
                );

            return _dbContext.Events.Any(x => x.Name == name);
        }
    }
}
