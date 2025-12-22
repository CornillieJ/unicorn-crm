using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services
{
    public class TopicsService : BaseService<Topic>, ITopicsService
    {
        private readonly ApplicationDbContext _dbContext;

        public TopicsService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.Topics)
        {
            _dbContext = dbContext;
        }

        protected override IQueryable<Topic> IncludeProperties(IQueryable<Topic> dbSet)
        {
            return _dbContext
                .Topics.Include(t => t.Sessions)
                .Include(t => t.Projects)
                .Include(t => t.Meetings)
                .AsQueryable();
        }

        public async Task<ResultModel<Topic>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not TopicCreateRequestModel createRequestModel)
                return ResultModel<Topic>.Failure(ErrorType.Validation, "Invalid request model");

            if (await DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Topic>.Failure(
                    ErrorType.Conflict,
                    "A topic with this name already exists"
                );

            return await ServiceHelper.TryAsync<Topic>(async () =>
            {
                var topic = new Topic
                {
                    Name = createRequestModel.Name?.Trim(),
                    Description = createRequestModel.Description?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                topic.Sessions =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Sessions,
                        createRequestModel.SessionIds
                    );
                topic.Projects =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Projects,
                        createRequestModel.ProjectIds
                    );
                topic.Meetings =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Meetings,
                        createRequestModel.MeetingIds
                    );

                var entry = await _dbContext.Topics.AddAsync(topic);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<Topic>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not TopicUpdateRequestModel updateRequestModel)
                return ResultModel<Topic>.Failure(ErrorType.Validation, "Invalid request model");


            if (await DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Topic>.Failure(
                ErrorType.Conflict,
                "A topic with this name already exists"
                );

            return await ServiceHelper.TryAsync<Topic>(async () =>
            {
                var topic = await IncludeProperties(_dbContext.Topics)
                    .FirstOrDefaultAsync(t => t.Id == updateRequestModel.Id);

                if (topic == null)
                    throw new KeyNotFoundException("Topic not found");

                topic.Name = updateRequestModel.Name?.Trim() ?? topic.Name;
                topic.Description = updateRequestModel.Description?.Trim() ?? topic.Description;
                topic.UpdatedAt = DateTime.UtcNow;

                topic.Sessions =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Sessions,
                        updateRequestModel.SessionIds
                    ) ?? topic.Sessions;
                topic.Projects =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Projects,
                        updateRequestModel.ProjectIds
                    ) ?? topic.Projects;
                topic.Meetings =
                    await GetRelatedEntityByIdsAsync(
                        _dbContext.Meetings,
                        updateRequestModel.MeetingIds
                    ) ?? topic.Meetings;

                var entry = _dbContext.Topics.Update(topic);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        private async Task<bool> DoesEntityAlreadyExist(TopicCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim() ?? string.Empty;

            if (requestModel is TopicUpdateRequestModel updateRequestModel)
                return await _dbContext.Topics.AnyAsync(x =>
                    x.Name == name && x.Id != updateRequestModel.Id
                );

            return await _dbContext.Topics.AnyAsync(x => x.Name == name);
        }
    }
}
