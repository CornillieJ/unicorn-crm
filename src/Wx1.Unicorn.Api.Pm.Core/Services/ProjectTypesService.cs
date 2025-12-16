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

public class ProjectTypesService : BaseService<ProjectType>, IProjectTypesService
{
    private readonly ApplicationDbContext _dbContext;

    public ProjectTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ProjectTypes)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<ProjectType> IncludeProperties(
        IQueryable<ProjectType> dbSet
    )
    {
        return dbSet.Include(pt => pt.Projects);
    }

    public async Task<ResultModel<ProjectType>> CreateNewAsync(
        ICreateRequestModel requestModel
    )
    {
        if (requestModel is not ProjectTypeCreateRequestModel createRequestModel)
            return ResultModel<ProjectType>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<ProjectType>.Failure(
                ErrorType.Conflict,
                "A project type with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProjectType>(async () =>
        {
            var projectType = new ProjectType()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.ProjectTypes.AddAsync(projectType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<ProjectType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not ProjectTypeUpdateRequestModel updateRequestModel)
            return ResultModel<ProjectType>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<ProjectType>.Failure(
                ErrorType.Conflict,
                "A project type with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProjectType>(async () =>
        {
            var projectType = await _dbContext.ProjectTypes.FirstOrDefaultAsync(pt =>
                pt.Id == updateRequestModel.Id
            );

            if (projectType == null)
                throw new KeyNotFoundException();

            projectType.Name = updateRequestModel.Name?.Trim();
            projectType.Description = updateRequestModel.Description?.Trim();
            projectType.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.ProjectTypes.Update(projectType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(ProjectTypeCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is ProjectTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.ProjectTypes.AnyAsync(pt =>
                pt.Name == name && pt.Id != updateRequestModel.Id
            );

        return await _dbContext.ProjectTypes.AnyAsync(pt => pt.Name == name);
    }
}
