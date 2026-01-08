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

namespace Wx1.Unicorn.Api.Pm.Core.Services
{
    public class ProjectsService : BaseService<Project>, IProjectsService
    {
        public IProjectStatusesService Statuses { get; }
        public IProjectTypesService Types { get; }
        private readonly ApplicationDbContext _dbContext;

        public ProjectsService(
            ApplicationDbContext dbContext,
            IProjectStatusesService statuses,
            IProjectTypesService types
        )
            : base(dbContext, dbContext.Projects)
        {
            _dbContext = dbContext;
            Statuses = statuses;
            Types = types;
        }

        protected override IQueryable<Project> IncludeProperties(IQueryable<Project> dbSet)
        {
            return dbSet
                .Include(p => p.ProjectType)
                .Include(p => p.ProjectStatus)
                .Include(p => p.RequestStatus)
                .Include(p => p.ProgressStatus)
                .Include(p => p.ClassificationLevel)
                .Include(p => p.Events)
                .Include(p => p.Topics)
                .Include(p => p.Documents)
                .AsSplitQuery();
        }

        public async Task<ResultModel<Project>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not ProjectCreateRequestModel createRequestModel)
                return ResultModel<Project>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Project>.Failure(
                    ErrorType.Conflict,
                    "A project with this name already exists"
                );

            return await ServiceHelper.TryAsync<Project>(async () =>
            {
                // Validate related entities
                var projectType = await GetRelatedEntityByIdAsync(
                    _dbContext.ProjectTypes,
                    createRequestModel.ProjectTypeId
                );
                var projectStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.ProjectStatuses,
                    createRequestModel.ProjectStatusId
                );
                var requestStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    createRequestModel.RequestStatusId
                );
                var progressStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    createRequestModel.ProgressStatusId
                );

                if (createRequestModel.ClassificationLevelId is Guid id && id != Guid.Empty)
                {
                    _ = await GetRelatedEntityByIdAsync(_dbContext.ClassificationLevels, id);
                }

                var events = await GetRelatedEntityByIdsAsync(
                    _dbContext.Events,
                    createRequestModel.EventIds
                );
                var topics = await GetRelatedEntityByIdsAsync(
                    _dbContext.Topics,
                    createRequestModel.TopicIds
                );
                var documents = await GetRelatedEntityByIdsAsync(
                    _dbContext.Documents,
                    createRequestModel.DocumentIds
                );

                var project = new Project
                {
                    Name = createRequestModel.Name?.Trim(),
                    Description = createRequestModel.Description?.Trim(),
                    GeographicZone = createRequestModel.GeographicZone?.Trim(),
                    ProjectTypeId = projectType.Id,
                    ProjectStatusId = projectStatus.Id,
                    RequestStatusId = requestStatus.Id,
                    ProgressStatusId = progressStatus.Id,
                    ClassificationLevelId = createRequestModel.ClassificationLevelId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Events = events ?? [],
                    Topics = topics ?? [],
                    Documents = documents ?? [],
                };

                var entry = await _dbContext.Projects.AddAsync(project);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<Project>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            if (requestModel is not ProjectUpdateRequestModel updateRequestModel)
                return ResultModel<Project>.Failure(ErrorType.Forbidden, "Invalid request model");

            if (await DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Project>.Failure(
                    ErrorType.Conflict,
                    "A project with this name already exists"
                );

            return await ServiceHelper.TryAsync<Project>(async () =>
            {
                var project = await _dbContext
                    .Projects.Include(project => project.Events)
                    .Include(project => project.Topics)
                    .Include(project => project.Documents)
                    .FirstOrDefaultAsync(x => x.Id == updateRequestModel.Id);
                if (project == null)
                    throw new KeyNotFoundException("Project not found");

                // Validate related entities
                var projectType = await GetRelatedEntityByIdAsync(
                    _dbContext.ProjectTypes,
                    updateRequestModel.ProjectTypeId
                );
                var projectStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.ProjectStatuses,
                    updateRequestModel.ProjectStatusId
                );
                var requestStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.RequestStatuses,
                    updateRequestModel.RequestStatusId
                );
                var progressStatus = await GetRelatedEntityByIdAsync(
                    _dbContext.ProgressStatuses,
                    updateRequestModel.ProgressStatusId
                );
                var events = await GetRelatedEntityByIdsAsync(
                    _dbContext.Events,
                    updateRequestModel.EventIds
                );
                var topics = await GetRelatedEntityByIdsAsync(
                    _dbContext.Topics,
                    updateRequestModel.TopicIds
                );
                var documents = await GetRelatedEntityByIdsAsync(
                    _dbContext.Documents,
                    updateRequestModel.DocumentIds
                );

                if (updateRequestModel.ClassificationLevelId is Guid id && id != Guid.Empty)
                {
                    _ = await GetRelatedEntityByIdAsync(_dbContext.ClassificationLevels, id);
                }

                project.Name = updateRequestModel.Name?.Trim() ?? project.Name;
                project.Description = updateRequestModel.Description?.Trim() ?? project.Description;
                project.GeographicZone =
                    updateRequestModel.GeographicZone?.Trim() ?? project.GeographicZone;
                project.ProjectTypeId = projectType.Id;
                project.ProjectStatusId = projectStatus.Id;
                project.RequestStatusId = requestStatus.Id;
                project.ProgressStatusId = progressStatus.Id;
                project.ClassificationLevelId = updateRequestModel.ClassificationLevelId;
                project.UpdatedAt = DateTime.UtcNow;
                project.Events = events ?? project.Events;
                project.Topics = topics ?? project.Topics;
                project.Documents = documents ?? project.Documents;

                var entry = _dbContext.Projects.Update(project);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
        }

        public async Task<ResultModel<IEnumerable<Project>>> GetByClassificationLevelIdAsync(
            Guid classificationId
        )
        {
            return await ServiceHelper.TryAsync<IEnumerable<Project>>(async () =>
            {
                return await _dbContext
                    .Projects.Where(x => x.ClassificationLevelId == classificationId)
                    .ToListAsync();
            });
        }

        private async Task<bool> DoesEntityAlreadyExist(ProjectCreateRequestModel requestModel)
        {
            string name = requestModel.Name?.Trim() ?? string.Empty;
            if (requestModel is ProjectUpdateRequestModel updateRequestModel)
                return await _dbContext.Projects.AnyAsync(x =>
                    x.Name == name && x.Id != updateRequestModel.Id
                );

            return await _dbContext.Projects.AnyAsync(x => x.Name == name);
        }
    }
}
