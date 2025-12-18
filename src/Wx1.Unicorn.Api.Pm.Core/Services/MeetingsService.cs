using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class MeetingsService : BaseService<Meeting>, IMeetingsService
{
    public IMeetingRoomService Rooms { get; }
    public IMeetingTypesService Types { get; }

    public MeetingsService(ApplicationDbContext dbContext, IMeetingRoomService rooms, IMeetingTypesService types)
        : base(dbContext, dbContext.Meetings)
    {
        Rooms = rooms;
        Types = types;
    }

    public Task<ResultModel<Meeting>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }

    public Task<ResultModel<Meeting>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
}
