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

public class InsightTypesService : BaseService<InsightType>, IInsightTypesService
{
    private readonly ApplicationDbContext _dbContext;

    public InsightTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.InsightTypes)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<InsightType> IncludeProperties(IQueryable<InsightType> dbSet)
    {
        return dbSet.Include(it => it.Insights);
    }

    public async Task<ResultModel<InsightType>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not InsightTypeCreateRequestModel createModel)
            return ResultModel<InsightType>.Failure(ErrorType.Validation, "Invalid request model");
        if (await DoesEntityAlreadyExistAsync(createModel))
            return ResultModel<InsightType>.Failure(ErrorType.Validation, "Name already exists");

        // Validate string properties
        if (createModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<InsightType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<InsightType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<InsightType>(async () =>
        {
            var insightType = new InsightType
            {
                Name = createModel.Name?.Trim(),
                Description = createModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.InsightTypes.AddAsync(insightType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<InsightType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not InsightTypeUpdateRequestModel updateModel)
            return ResultModel<InsightType>.Failure(ErrorType.Validation, "Invalid request model");
        if (await DoesEntityAlreadyExistAsync(updateModel))
            return ResultModel<InsightType>.Failure(ErrorType.Validation, "Name already exists");

        // Validate string properties
        if (updateModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<InsightType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<InsightType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<InsightType>(async () =>
        {
            var insightType = await _dbContext.InsightTypes.FirstOrDefaultAsync(dt =>
                dt.Id == updateModel.Id
            );

            if (insightType == null)
                throw new KeyNotFoundException("Insight type not found");

            insightType.Name = updateModel.Name?.Trim() ?? insightType.Name;
            insightType.Description = updateModel.Description?.Trim() ?? insightType.Description;
            insightType.UpdatedAt = DateTime.UtcNow;

            _dbContext.InsightTypes.Update(insightType);
            await _dbContext.SaveChangesAsync();
            return insightType;
        });
    }

    private async Task<bool> DoesEntityAlreadyExistAsync(InsightTypeCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;

        if (requestModel is InsightTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.InsightTypes.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.InsightTypes.AnyAsync(x => x.Name == name);
    }
}
