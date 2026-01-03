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

public class ClassificationLevelsService
    : BaseService<ClassificationLevel>,
        IClassificationLevelsService
{
    private readonly ApplicationDbContext _dbContext;

    public ClassificationLevelsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ClassificationLevels)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<ClassificationLevel> IncludeProperties(
        IQueryable<ClassificationLevel> dbSet
    )
    {
        return dbSet.Include(cl => cl.Projects).Include(cl => cl.Meetings);
    }

    public async Task<ResultModel<ClassificationLevel>> CreateNewAsync(
        ICreateRequestModel requestModel
    )
    {
        if (requestModel is not ClassificationLevelCreateRequestModel createRequestModel)
            return ResultModel<ClassificationLevel>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<ClassificationLevel>.Failure(
                ErrorType.Conflict,
                "A classification level with this name already exists"
            );

        return await ServiceHelper.TryAsync<ClassificationLevel>(async () =>
        {
            var classificationLevel = new ClassificationLevel()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.ClassificationLevels.AddAsync(classificationLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<ClassificationLevel>> UpdateAsync(
        IUpdateRequestModel requestModel
    )
    {
        if (requestModel is not ClassificationLevelUpdateRequestModel updateRequestModel)
            return ResultModel<ClassificationLevel>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<ClassificationLevel>.Failure(
                ErrorType.Conflict,
                "A classification level with this name already exists"
            );

        return await ServiceHelper.TryAsync<ClassificationLevel>(async () =>
        {
            var classificationLevel = await _dbContext.ClassificationLevels.FirstOrDefaultAsync(
                cl => cl.Id == updateRequestModel.Id
            );

            if (classificationLevel == null)
                throw new KeyNotFoundException("Classification level not found");

            classificationLevel.Name = updateRequestModel.Name?.Trim();
            classificationLevel.Description = updateRequestModel.Description?.Trim();
            classificationLevel.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.ClassificationLevels.Update(classificationLevel);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(
        ClassificationLevelCreateRequestModel requestModel
    )
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is ClassificationLevelUpdateRequestModel updateRequestModel)
            return await _dbContext.ClassificationLevels.AnyAsync(cl =>
                cl.Name == name && cl.Id != updateRequestModel.Id
            );

        return await _dbContext.ClassificationLevels.AnyAsync(cl => cl.Name == name);
    }
}
