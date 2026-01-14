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

public class SessionTypeService : BaseService<SessionType>, ISessionTypeService
{
    private readonly ApplicationDbContext _dbContext;

    public SessionTypeService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.SessionTypes)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<SessionType> IncludeProperties(IQueryable<SessionType> dbSet)
    {
        return dbSet.Include(st => st.Sessions);
    }

    public async Task<ResultModel<SessionType>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not SessionTypeCreateRequestModel createRequestModel)
            return ResultModel<SessionType>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<SessionType>.Failure(
                ErrorType.Conflict,
                "A session type with this name already exists"
            );

        return await ServiceHelper.TryAsync<SessionType>(async () =>
        {
            var sessionType = new SessionType()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.SessionTypes.AddAsync(sessionType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<SessionType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not SessionTypeUpdateRequestModel updateRequestModel)
            return ResultModel<SessionType>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<SessionType>.Failure(
                ErrorType.Conflict,
                "A session type with this name already exists"
            );

        return await ServiceHelper.TryAsync<SessionType>(async () =>
        {
            var sessionType = await _dbContext.SessionTypes.FirstOrDefaultAsync(st =>
                st.Id == updateRequestModel.Id
            );

            if (sessionType == null)
                throw new KeyNotFoundException("Session type not found");

            sessionType.Name = updateRequestModel.Name?.Trim() ?? sessionType.Name;
            sessionType.Description =
                updateRequestModel.Description?.Trim() ?? sessionType.Description;
            sessionType.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.SessionTypes.Update(sessionType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(SessionTypeCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();

        if (requestModel is SessionTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.SessionTypes.AnyAsync(pt =>
                pt.Name == name && pt.Id != updateRequestModel.Id
            );

        return await _dbContext.SessionTypes.AnyAsync(pt => pt.Name == name);
    }
}
