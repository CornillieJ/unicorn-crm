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

public class SessionsService : BaseService<Session>, ISessionsService
{
    private readonly ApplicationDbContext _dbContext;
    public ISessionTypeService Types { get; set; }

    public SessionsService(ApplicationDbContext dbContext, ISessionTypeService sessionTypes)
        : base(dbContext, dbContext.Sessions)
    {
        _dbContext = dbContext;
        Types = sessionTypes;
    }

    protected override IQueryable<Session> IncludeProperties(IQueryable<Session> dbSet)
    {
        return dbSet
            .Include(s => s.SessionType)
            .Include(s => s.Meeting)
            .Include(s => s.Topic)
            .Include(s => s.RequestStatus)
            .Include(s => s.ProgressStatus)
            .AsSplitQuery();
    }

    public async Task<ResultModel<IEnumerable<Session>>> GetByTypeIdAsync(Guid typeId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Session>>(async () =>
        {
            var typeResult = await Types.GetByIdAsync(typeId);
            if (!typeResult.IsSuccess)
                throw new KeyNotFoundException("Session type not found");

            var sessions = await IncludeProperties(_dbContext.Sessions)
                .Where(s => s.SessionTypeId == typeId)
                .ToListAsync();
            return sessions;
        });
    }

    public async Task<ResultModel<Session>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not SessionCreateRequestModel createRequestModel)
            return ResultModel<Session>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Session>.Failure(
                ErrorType.Conflict,
                "A session with this name at this time already exists"
            );

        return await ServiceHelper.TryAsync<Session>(async () =>
        {
            var session = new Session
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                StartDateTime = createRequestModel.StartDate,
                EndDateTime = createRequestModel.EndDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            session.SessionType =
                await GetRelatedEntityByIdAsync(
                    _dbContext.SessionTypes,
                    createRequestModel.SessionTypeId
                ) ?? session.SessionType;
            session.Meeting =
                await GetRelatedEntityByIdAsync(_dbContext.Meetings, createRequestModel.MeetingId)
                ?? session.Meeting;
            session.Topic =
                await GetRelatedEntityByIdAsync(_dbContext.Topics, createRequestModel.TopicId)
                ?? session.Topic;
            session.RequestStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    createRequestModel.RequestStatusId
                ) ?? session.RequestStatus;
            session.ProgressStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    createRequestModel.ProgressStatusId
                ) ?? session.ProgressStatus;

            var entry = await _dbContext.Sessions.AddAsync(session);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Session>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not SessionUpdateRequestModel updateRequestModel)
            return ResultModel<Session>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Session>.Failure(
                ErrorType.Conflict,
                "A session with this name at this time already exists"
            );

        return await ServiceHelper.TryAsync<Session>(async () =>
        {
            var session = await IncludeProperties(_dbContext.Sessions)
                .FirstOrDefaultAsync(s => s.Id == updateRequestModel.Id);

            if (session == null)
                throw new KeyNotFoundException("Session not found");

            session.Name = updateRequestModel.Name?.Trim() ?? session.Name;
            session.Description = updateRequestModel.Description?.Trim() ?? session.Description;

            if (updateRequestModel.EndDate < updateRequestModel.StartDate)
                throw new ArgumentException("De einddatum kan niet voor de startdatum liggen");

            session.StartDateTime = updateRequestModel.StartDate;
            session.EndDateTime = updateRequestModel.EndDate;
            session.UpdatedAt = DateTime.UtcNow;
            session.SessionType =
                await GetRelatedEntityByIdAsync(
                    _dbContext.SessionTypes,
                    updateRequestModel.SessionTypeId
                ) ?? session.SessionType;
            session.Meeting =
                await GetRelatedEntityByIdAsync(_dbContext.Meetings, updateRequestModel.MeetingId)
                ?? session.Meeting;
            session.Topic =
                await GetRelatedEntityByIdAsync(_dbContext.Topics, updateRequestModel.TopicId)
                ?? session.Topic;
            session.RequestStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    updateRequestModel.RequestStatusId
                ) ?? session.RequestStatus;
            session.ProgressStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    updateRequestModel.ProgressStatusId
                ) ?? session.ProgressStatus;

            var entry = _dbContext.Sessions.Update(session);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(SessionCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;

        if (requestModel is SessionUpdateRequestModel updateRequestModel)
            return await _dbContext.Sessions.AnyAsync(s =>
                s.Name == name
                && s.StartDateTime == updateRequestModel.StartDate
                && s.Id != updateRequestModel.Id
            );

        return await _dbContext.Sessions.AnyAsync(s =>
            s.Name == name && s.StartDateTime == requestModel.StartDate
        );
    }
}
