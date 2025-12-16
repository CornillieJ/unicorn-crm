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

public class MeetingRoomsService : BaseService<MeetingRoom>, IMeetingRoomService
{
    private readonly ApplicationDbContext _dbContext;

    public MeetingRoomsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.MeetingRooms)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<MeetingRoom> IncludeProperties(
        IQueryable<MeetingRoom> dbSet
    )
    {
        return dbSet.Include(mr => mr.Meetings);
    }

    public async Task<ResultModel<MeetingRoom>> CreateNewAsync(
        ICreateRequestModel requestModel
    )
    {
        if (requestModel is not MeetingRoomCreateRequestModel createRequestModel)
            return ResultModel<MeetingRoom>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (createRequestModel.AmountOfSeats <= 0)
            return ResultModel<MeetingRoom>.Failure(
                ErrorType.Validation,
                "Capacity must be greater than 0"
            );
        
        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<MeetingRoom>.Failure(
                ErrorType.Conflict,
                "A meeting room with this name already exists"
            );

        return await ServiceHelper.TryAsync<MeetingRoom>(async () =>
        {
            var meetingRoom = new MeetingRoom()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                AmountOfSeats = createRequestModel.AmountOfSeats, 
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            meetingRoom.Meetings = await GetRelatedEntityByIdsAsync(_dbContext.Meetings,createRequestModel.MeetingIds)?? meetingRoom.Meetings;
            

            var entry = await _dbContext.MeetingRooms.AddAsync(meetingRoom);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<MeetingRoom>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not MeetingRoomUpdateRequestModel updateRequestModel)
            return ResultModel<MeetingRoom>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (updateRequestModel.AmountOfSeats <= 0)
            return ResultModel<MeetingRoom>.Failure(
            ErrorType.Validation,
            "Capacity must be greater than 0"
            );
        
        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<MeetingRoom>.Failure(
                ErrorType.Conflict,
                "A meeting room with this name already exists"
            );

        return await ServiceHelper.TryAsync<MeetingRoom>(async () =>
        {
            var meetingRoom = await IncludeProperties(_dbContext.MeetingRooms)
                .FirstOrDefaultAsync(mr => mr.Id == updateRequestModel.Id);

            if (meetingRoom == null)
                throw new KeyNotFoundException("Meeting room not found");

            meetingRoom.Name = updateRequestModel.Name?.Trim();
            meetingRoom.Description = updateRequestModel.Description?.Trim();
            meetingRoom.AmountOfSeats = updateRequestModel.AmountOfSeats;
            meetingRoom.UpdatedAt = DateTime.UtcNow;
            meetingRoom.Meetings = await GetRelatedEntityByIdsAsync(_dbContext.Meetings,updateRequestModel.MeetingIds)?? meetingRoom.Meetings;

            var entry = _dbContext.MeetingRooms.Update(meetingRoom);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(MeetingRoomCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is MeetingRoomUpdateRequestModel updateRequestModel)
            return await _dbContext.MeetingRooms.AnyAsync(mr =>
                mr.Name == name && mr.Id != updateRequestModel.Id
            );

        return await _dbContext.MeetingRooms.AnyAsync(mr => mr.Name == name);
    }
}
