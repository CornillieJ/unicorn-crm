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

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class ProgressStatusesService : BaseService<ProgressStatus>, IProgressStatusesService
{
    private readonly ApplicationDbContext _dbContext;

    public ProgressStatusesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ProgressStatuses)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<ProgressStatus> IncludeProperties(
        IQueryable<ProgressStatus> dbSet
    )
    {
        return dbSet
            .Include(ps => ps.Projects)
            .Include(ps => ps.Meetings)
            .Include(ps => ps.Sessions)
            .Include(ps => ps.Events)
            .AsSplitQuery();
    }

    public async Task<ResultModel<ProgressStatus>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not ProgressStatusCreateRequestModel createRequestModel)
            return ResultModel<ProgressStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<ProgressStatus>.Failure(
                ErrorType.Conflict,
                "A progress status with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProgressStatus>(async () =>
        {
            var projects = await GetRelatedEntityByIdsAsync(
                _dbContext.Projects,
                createRequestModel.ProjectIds
            );
            var meetings = await GetRelatedEntityByIdsAsync(
                _dbContext.Meetings,
                createRequestModel.MeetingIds
            );
            var sessions = await GetRelatedEntityByIdsAsync(
                _dbContext.Sessions,
                createRequestModel.SessionIds
            );
            var events = await GetRelatedEntityByIdsAsync(
                _dbContext.Events,
                createRequestModel.EventIds
            );
            var progressStatus = new ProgressStatus()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Projects = projects ?? [],
                Meetings = meetings ?? [],
                Sessions = sessions ?? [],
                Events = events ?? [],
            };

            var entry = await _dbContext.ProgressStatuses.AddAsync(progressStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<ProgressStatus>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not ProgressStatusUpdateRequestModel updateRequestModel)
            return ResultModel<ProgressStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<ProgressStatus>.Failure(
                ErrorType.Conflict,
                "A progress status with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProgressStatus>(async () =>
        {
            var progressStatus = await _dbContext
                .ProgressStatuses.Include(progressStatus => progressStatus.Projects)
                .Include(progressStatus => progressStatus.Meetings)
                .Include(progressStatus => progressStatus.Sessions)
                .Include(progressStatus => progressStatus.Events)
                .FirstOrDefaultAsync(ps => ps.Id == updateRequestModel.Id);

            if (progressStatus == null)
                throw new KeyNotFoundException("Progress status not found");

            var projects = await GetRelatedEntityByIdsAsync(
                _dbContext.Projects,
                updateRequestModel.ProjectIds
            );
            var meetings = await GetRelatedEntityByIdsAsync(
                _dbContext.Meetings,
                updateRequestModel.MeetingIds
            );
            var sessions = await GetRelatedEntityByIdsAsync(
                _dbContext.Sessions,
                updateRequestModel.SessionIds
            );
            var events = await GetRelatedEntityByIdsAsync(
                _dbContext.Events,
                updateRequestModel.EventIds
            );

            progressStatus.Name = updateRequestModel.Name?.Trim();
            progressStatus.Description = updateRequestModel.Description?.Trim();
            progressStatus.Projects = projects ?? progressStatus.Projects;
            progressStatus.Meetings = meetings ?? progressStatus.Meetings;
            progressStatus.Sessions = sessions ?? progressStatus.Sessions;
            progressStatus.Events = events ?? progressStatus.Events;
            progressStatus.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.ProgressStatuses.Update(progressStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(ProgressStatusCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is ProgressStatusUpdateRequestModel updateRequestModel)
            return await _dbContext.ProgressStatuses.AnyAsync(ps =>
                ps.Name == name && ps.Id != updateRequestModel.Id
            );

        return await _dbContext.ProgressStatuses.AnyAsync(ps => ps.Name == name);
    }
}
