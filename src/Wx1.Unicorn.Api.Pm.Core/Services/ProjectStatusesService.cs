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

public class ProjectStatusesService : BaseService<ProjectStatus>, IProjectStatusesService
{
    private readonly ApplicationDbContext _dbContext;

    public ProjectStatusesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.ProjectStatuses)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<ProjectStatus> IncludeProperties(
        IQueryable<ProjectStatus> dbSet
    )
    {
        return dbSet.Include(ps => ps.Projects);
    }

    public async Task<ResultModel<ProjectStatus>> CreateNewAsync(
        ICreateRequestModel requestModel
    )
    {
        if (requestModel is not ProjectStatusCreateRequestModel createRequestModel)
            return ResultModel<ProjectStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<ProjectStatus>.Failure(
                ErrorType.Conflict,
                "A project status with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProjectStatus>(async () =>
        {
            var projectStatus = new ProjectStatus()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.ProjectStatuses.AddAsync(projectStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<ProjectStatus>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not ProjectStatusUpdateRequestModel updateRequestModel)
            return ResultModel<ProjectStatus>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<ProjectStatus>.Failure(
                ErrorType.Conflict,
                "A project status with this name already exists"
            );

        return await ServiceHelper.TryAsync<ProjectStatus>(async () =>
        {
            var projectStatus = await _dbContext.ProjectStatuses.FirstOrDefaultAsync(ps =>
                ps.Id == updateRequestModel.Id
            );

            if (projectStatus == null)
                throw new KeyNotFoundException("Project status not found");

            projectStatus.Name = updateRequestModel.Name?.Trim();
            projectStatus.Description = updateRequestModel.Description?.Trim();
            projectStatus.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.ProjectStatuses.Update(projectStatus);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(ProjectStatusCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is ProjectStatusUpdateRequestModel updateRequestModel)
            return await _dbContext.ProjectStatuses.AnyAsync(ps =>
                ps.Name == name && ps.Id != updateRequestModel.Id
            );

        return await _dbContext.ProjectStatuses.AnyAsync(ps => ps.Name == name);
    }
}
