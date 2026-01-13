using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Extensions;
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

    public async Task<ResultModel<SessionType>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not SessionTypeCreateRequestModel createModel)
            return ResultModel<SessionType>.Failure(ErrorType.Validation, "Invalid request model");

        if (await DoesEntityAlreadyExistAsync(createModel))
            return ResultModel<SessionType>.Failure(ErrorType.Conflict, "Name already exists");

        // Validate string properties
        if (createModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<SessionType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<SessionType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<SessionType>(async () =>
        {
            var sessionType = new SessionType
            {
                Name = createModel.Name?.Trim(),
                Description = createModel.Description?.Trim(),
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
        if (requestModel is not SessionTypeUpdateRequestModel updateModel)
            return ResultModel<SessionType>.Failure(ErrorType.Validation, "Invalid request model");

        if (await DoesEntityAlreadyExistAsync(updateModel))
            return ResultModel<SessionType>.Failure(ErrorType.Conflict, "Name already exists");

        // Validate string properties
        if (updateModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<SessionType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<SessionType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<SessionType>(async () =>
        {
            var sessionType = await _dbContext.SessionTypes.FirstOrDefaultAsync(dt =>
                dt.Id == updateModel.Id
            );

            if (sessionType == null)
                throw new KeyNotFoundException("session type not found");

            sessionType.Name = updateModel.Name?.Trim() ?? sessionType.Name;
            sessionType.Description = updateModel.Description?.Trim() ?? sessionType.Description;
            sessionType.UpdatedAt = DateTime.UtcNow;

            _dbContext.SessionTypes.Update(sessionType);
            await _dbContext.SaveChangesAsync();
            return sessionType;
        });
    }

    private async Task<bool> DoesEntityAlreadyExistAsync(
        SessionTypeCreateRequestModel requestModel
    )
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;

        if (requestModel is SessionTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.SessionTypes.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.SessionTypes.AnyAsync(x => x.Name == name);
    }
}
