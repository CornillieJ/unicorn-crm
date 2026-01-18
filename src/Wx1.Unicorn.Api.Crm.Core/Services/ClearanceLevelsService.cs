using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class ClearanceLevelsService : BaseService<ClearanceLevel>, IClearanceLevelService
{
    private readonly ApplicationDbContext _dbContext;

    public ClearanceLevelsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ClearanceLevels)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<ClearanceLevel> IncludeProperties(
        IQueryable<ClearanceLevel> dbSet
    )
    {
        return dbSet.Include(cl => cl.People).AsSplitQuery();
    }

    public async Task<ResultModel<ClearanceLevel>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not ClearanceLevelCreateRequestModel createRequestModel)
            return ResultModel<ClearanceLevel>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<ClearanceLevel>.Failure(
                ErrorType.Conflict,
                "A clearance level with this name already exists"
            );

        return await ServiceHelper.TryAsync<ClearanceLevel>(async () =>
        {
            var clearanceLevel = new ClearanceLevel()
            {
                Name = createRequestModel.Name?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.ClearanceLevels.AddAsync(clearanceLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<ClearanceLevel>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not ClearanceLevelUpdateRequestModel updateRequestModel)
            return ResultModel<ClearanceLevel>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<ClearanceLevel>.Failure(
                ErrorType.Conflict,
                "A clearance level with this name already exists"
            );

        return await ServiceHelper.TryAsync<ClearanceLevel>(async () =>
        {
            var clearanceLevel = await _dbContext.ClearanceLevels.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );

            if (clearanceLevel == null)
                throw new KeyNotFoundException();

            clearanceLevel.Name = updateRequestModel.Name?.Trim();
            clearanceLevel.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.ClearanceLevels.Update(clearanceLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(ClearanceLevelCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;

        if (requestModel is ClearanceLevelUpdateRequestModel updateRequestModel)
            return await _dbContext.ClearanceLevels.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.ClearanceLevels.AnyAsync(x => x.Name == name);
    }
}
