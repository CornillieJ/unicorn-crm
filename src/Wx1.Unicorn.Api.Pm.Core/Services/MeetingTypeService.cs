using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class MeetingTypeService : BaseService<MeetingType>, IMeetingTypeService
{
    private readonly ApplicationDbContext _dbContext;
    public MeetingTypeService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.MeetingTypes) 
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<MeetingType> IncludeProperties(IQueryable<MeetingType> dbSet)
    {
        return dbSet.Include(m => m.Meetings).AsSplitQuery();
    }

    public Task<ResultModel<MeetingType>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }

    public Task<ResultModel<MeetingType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }

    private async Task<bool> DoesEntityAlreadyExist(MeetingTypeCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();

        if (requestModel is MeetingTypeUpdateRequestModel createRequestModel)
            return await _dbContext.MeetingTypes.AnyAsync(mt =>
                mt.Id != createRequestModel.Id &&
                mt.Name == name
            );

        return await _dbContext.MeetingTypes.AnyAsync(mt => mt.Name == name);
    }
}


