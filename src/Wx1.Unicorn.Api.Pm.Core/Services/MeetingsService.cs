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

public class MeetingsService : BaseService<Meeting>, IMeetingsService
{
    private readonly ApplicationDbContext _dbContext;
    public IMeetingRoomService Rooms { get; }
    public IMeetingTypesService Types { get; }

    public MeetingsService(
        ApplicationDbContext dbContext,
        IMeetingRoomService meetingRoomService,
        IMeetingTypesService types
    )
        : base(dbContext, dbContext.Meetings)
    {
        _dbContext = dbContext;
        Rooms = meetingRoomService;
        Types = types;
    }

    protected override IQueryable<Meeting> IncludeProperties(IQueryable<Meeting> dbSet)
    {
        return dbSet
            .Include(m => m.Event)
            .Include(m => m.MeetingType)
            .Include(m => m.MeetingRoom)
            .Include(m => m.Documents)
            .Include(m => m.ClassificationLevel)
            .Include(m => m.ProgressStatus)
            .Include(m => m.RequestStatus)
            .Include(m => m.SecurityLevel)
            .Include(m => m.Topics)
            .Include(m => m.Sessions)
            .ThenInclude(s => s.SessionType)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Meeting>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not MeetingCreateRequestModel createRequestModel)
            return ResultModel<Meeting>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Meeting>.Failure(
                ErrorType.Conflict,
                "A meeting with this name at this time already exists"
            );

        return await ServiceHelper.TryAsync<Meeting>(async () =>
        {
            var meeting = new Meeting
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                ExtraRequirements = createRequestModel.ExtraRequirements?.Trim(),
                StartDate = createRequestModel.StartDate,
                EndDate = createRequestModel.EndDate,
                EventId = createRequestModel.EventId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            meeting.SecurityLevel =
                await GetRelatedEntityByIdAsync(
                    _dbContext.SecurityLevels,
                    createRequestModel.SecurityLevelId
                ) ?? meeting.SecurityLevel;
            meeting.ClassificationLevel =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ClassificationLevels,
                    createRequestModel.ClassificationLevelId
                ) ?? meeting.ClassificationLevel;
            meeting.RequestStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    createRequestModel.RequestStatusId
                ) ?? meeting.RequestStatus;
            meeting.ProgressStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    createRequestModel.ProgressStatusId
                ) ?? meeting.ProgressStatus;
            meeting.Event =
                await GetRelatedEntityByIdAsync(_dbContext.Events, createRequestModel.EventId)
                ?? meeting.Event;
            meeting.MeetingType =
                await GetRelatedEntityByIdAsync(
                    _dbContext.MeetingTypes,
                    createRequestModel.MeetingTypeId
                ) ?? meeting.MeetingType;
            meeting.MeetingRoom =
                await GetRelatedEntityByIdAsync(
                    _dbContext.MeetingRooms,
                    createRequestModel.MeetingRoomId ?? Guid.Empty
                ) ?? meeting.MeetingRoom;

            meeting.Topics =
                await GetRelatedEntityByIdsAsync(_dbContext.Topics, createRequestModel.TopicIds)
                ?? meeting.Topics;
            meeting.Sessions =
                await GetRelatedEntityByIdsAsync(_dbContext.Sessions, createRequestModel.SessionIds)
                ?? meeting.Sessions;
            meeting.Documents =
                await GetRelatedEntityByIdsAsync(
                    _dbContext.Documents,
                    createRequestModel.DocumentIds
                ) ?? meeting.Documents;

            var entry = await _dbContext.Meetings.AddAsync(meeting);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Meeting>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not MeetingUpdateRequestModel updateRequestModel)
            return ResultModel<Meeting>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Meeting>.Failure(
                ErrorType.Conflict,
                "A meeting with this name at this time already exists"
            );

        return await ServiceHelper.TryAsync<Meeting>(async () =>
        {
            var meeting = await IncludeProperties(_dbContext.Meetings)
                .FirstOrDefaultAsync(m => m.Id == updateRequestModel.Id);

            if (meeting == null)
                throw new KeyNotFoundException("Meeting not found");

            meeting.Name = updateRequestModel.Name?.Trim() ?? meeting.Name;
            meeting.Description = updateRequestModel.Description?.Trim() ?? meeting.Description;
            meeting.ExtraRequirements =
                updateRequestModel.ExtraRequirements?.Trim() ?? meeting.ExtraRequirements;
            meeting.StartDate = updateRequestModel.StartDate;
            meeting.EndDate = updateRequestModel.EndDate;
            meeting.UpdatedAt = DateTime.UtcNow;

            meeting.SecurityLevel =
                await GetRelatedEntityByIdAsync(
                    _dbContext.SecurityLevels,
                    updateRequestModel.SecurityLevelId
                ) ?? meeting.SecurityLevel;
            meeting.ClassificationLevel =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ClassificationLevels,
                    updateRequestModel.ClassificationLevelId
                ) ?? meeting.ClassificationLevel;
            meeting.RequestStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    updateRequestModel.RequestStatusId
                ) ?? meeting.RequestStatus;
            meeting.ProgressStatus =
                await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    updateRequestModel.ProgressStatusId
                ) ?? meeting.ProgressStatus;
            meeting.Event =
                await GetRelatedEntityByIdAsync(_dbContext.Events, updateRequestModel.EventId)
                ?? meeting.Event;
            meeting.MeetingType =
                await GetRelatedEntityByIdAsync(
                    _dbContext.MeetingTypes,
                    updateRequestModel.MeetingTypeId
                ) ?? meeting.MeetingType;
            meeting.MeetingRoom =
                await GetRelatedEntityByIdAsync(
                    _dbContext.MeetingRooms,
                    updateRequestModel.MeetingRoomId ?? Guid.Empty
                ) ?? meeting.MeetingRoom;

            meeting.Topics =
                await GetRelatedEntityByIdsAsync(_dbContext.Topics, updateRequestModel.TopicIds)
                ?? meeting.Topics;
            meeting.Sessions =
                await GetRelatedEntityByIdsAsync(_dbContext.Sessions, updateRequestModel.SessionIds)
                ?? meeting.Sessions;
            meeting.Documents =
                await GetRelatedEntityByIdsAsync(
                    _dbContext.Documents,
                    updateRequestModel.DocumentIds
                ) ?? meeting.Documents;

            var entry = _dbContext.Meetings.Update(meeting);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByTypeIdAsync(Guid meetingTypeId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.MeetingTypeId == meetingTypeId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetBySecurityLevelIdAsync(
        Guid securityLevelId
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.SecurityLevelId == securityLevelId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByClassificationLevelIdAsync(
        Guid classificationLevelId
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.ClassificationLevelId == classificationLevelId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByProjectIdAsync(Guid projectId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.Event.ProjectId == projectId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByRoomIdAsync(Guid roomId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.MeetingRoomId == roomId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByProgressStatusId(
        Guid progressStatusId
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.ProgressStatusId == progressStatusId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByEventIdAsync(Guid eventId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.EventId == eventId)
                .ToListAsync();
        });
    }

    public async Task<ResultModel<IEnumerable<Meeting>>> GetByDateAsync(DateTime date)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Meeting>>(async () =>
        {
            return await IncludeProperties(_dbContext.Meetings)
                .Where(m => m.StartDate <= date && m.EndDate >= date)
                .ToListAsync();
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(MeetingCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;
        if (requestModel is MeetingUpdateRequestModel updateRequestModel)
            return await _dbContext.Meetings.AnyAsync(m =>
                m.Name == name
                && m.StartDate == updateRequestModel.StartDate
                && m.Id != updateRequestModel.Id
            );

        return await _dbContext.Meetings.AnyAsync(m =>
            m.Name == name && m.StartDate == requestModel.StartDate
        );
    }
}
