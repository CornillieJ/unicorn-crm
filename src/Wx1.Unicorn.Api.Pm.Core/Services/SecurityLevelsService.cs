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

public class SecurityLevelsService : BaseService<SecurityLevel>, ISecurityLevelsService
{
    private readonly ApplicationDbContext _dbContext;

    public SecurityLevelsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.SecurityLevels)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<SecurityLevel> IncludeProperties(IQueryable<SecurityLevel> dbSet)
    {
        return dbSet.Include(sl => sl.Meetings);
    }

    public async Task<ResultModel<SecurityLevel>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not SecurityLevelCreateRequestModel createRequestModel)
            return ResultModel<SecurityLevel>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<SecurityLevel>.Failure(
                ErrorType.Conflict,
                "A security level with this name already exists"
            );

        return await ServiceHelper.TryAsync<SecurityLevel>(async () =>
        {
            var securityLevel = new SecurityLevel()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.SecurityLevels.AddAsync(securityLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<SecurityLevel>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not SecurityLevelUpdateRequestModel updateRequestModel)
            return ResultModel<SecurityLevel>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<SecurityLevel>.Failure(
                ErrorType.Conflict,
                "A security level with this name already exists"
            );

        return await ServiceHelper.TryAsync<SecurityLevel>(async () =>
        {
            var securityLevel = await _dbContext.SecurityLevels.FirstOrDefaultAsync(sl =>
                sl.Id == updateRequestModel.Id
            );

            if (securityLevel == null)
                throw new KeyNotFoundException("Security level not found");

            securityLevel.Name = updateRequestModel.Name?.Trim() ?? securityLevel.Name;
            securityLevel.Description =
                updateRequestModel.Description?.Trim() ?? securityLevel.Description;
            securityLevel.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.SecurityLevels.Update(securityLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(SecurityLevelCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is SecurityLevelUpdateRequestModel updateRequestModel)
            return await _dbContext.SecurityLevels.AnyAsync(sl =>
                sl.Name == name && sl.Id != updateRequestModel.Id
            );

        return await _dbContext.SecurityLevels.AnyAsync(sl => sl.Name == name);
    }
}
