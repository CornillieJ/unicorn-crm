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

public class RequestStatusService : BaseService<RequestStatus>, IRequestStatusService
{
    private readonly ApplicationDbContext _dbContext;

    public RequestStatusService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.RequestStatuses) 
    { 
        _dbContext = dbContext;
    }
    protected override IQueryable<RequestStatus> IncludeProperties(
        IQueryable<RequestStatus> dbSet
    )
    {
        return dbSet
            .Include(rs => rs.Projects)
            .Include(rs => rs.Meetings)
            .Include(rs => rs.Sessions)
            .Include(rs => rs.Events)
            .AsSplitQuery();
    }

    public async Task<ResultModel<RequestStatus>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not RequestStatusCreateRequestModel createRequestModel)
            return ResultModel<RequestStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<RequestStatus>.Failure(
                ErrorType.Conflict,
                "A request status with this name already exists"
            );

        return await ServiceHelper.TryAsync<RequestStatus>(async () =>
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
            var requestStatus = new RequestStatus()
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

            var entry = await _dbContext.RequestStatuses.AddAsync(requestStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<RequestStatus>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not RequestStatusUpdateRequestModel updateRequestModel)
            return ResultModel<RequestStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<RequestStatus>.Failure(
                ErrorType.Conflict,
                "A request status with this name already exists"
            );

        return await ServiceHelper.TryAsync<RequestStatus>(async () =>
        {
            var requestStatus = await _dbContext
                .RequestStatuses.Include(requestStatus => requestStatus.Projects)
                .Include(requestStatus => requestStatus.Meetings)
                .Include(requestStatus => requestStatus.Sessions)
                .Include(requestStatus => requestStatus.Events)
                .FirstOrDefaultAsync(rs => rs.Id == updateRequestModel.Id);

            if (requestStatus == null)
                throw new KeyNotFoundException("Request status not found");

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

            requestStatus.Name = updateRequestModel.Name?.Trim();
            requestStatus.Description = updateRequestModel.Description?.Trim();
            requestStatus.Projects = projects ?? requestStatus.Projects;
            requestStatus.Meetings = meetings ?? requestStatus.Meetings;
            requestStatus.Sessions = sessions ?? requestStatus.Sessions;
            requestStatus.Events = events ?? requestStatus.Events;
            requestStatus.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.RequestStatuses.Update(requestStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(RequestStatusCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is RequestStatusUpdateRequestModel updateRequestModel)
            return await _dbContext.RequestStatuses.AnyAsync(rs =>
                rs.Name == name && rs.Id != updateRequestModel.Id
            );

        return await _dbContext.RequestStatuses.AnyAsync(rs => rs.Name == name);
    }
}
