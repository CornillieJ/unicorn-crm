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

public class DocumentsService : BaseService<Document>, IDocumentsService
{
    private readonly ApplicationDbContext _dbContext;

    public IDocumentTypesService Types { get; }

    public DocumentsService(ApplicationDbContext dbContext, IDocumentTypesService documentTypes)
        : base(dbContext, dbContext.Documents)
    {
        _dbContext = dbContext;
        Types = documentTypes;
    }

    protected override IQueryable<Document> IncludeProperties(IQueryable<Document> dbSet)
    {
        return dbSet
            .Include(d => d.Type)
            .Include(d => d.Projects)
            .Include(d => d.Meetings)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Document>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not DocumentCreateRequestModel createRequestModel)
            return ResultModel<Document>.Failure(ErrorType.Forbidden, "Invalid request model");

        return await ServiceHelper.TryAsync<Document>(async () =>
        {
            var document = new Document()
            {
                Name = createRequestModel.Name?.Trim(),
                DocumentUrl = createRequestModel.DocumentUrl?.Trim(),
                ContentType = createRequestModel.ContentType?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            document.Type = await GetRelatedEntityByIdAsync(_dbContext.DocumentTypes, createRequestModel.TypeId) ?? throw new KeyNotFoundException("DocumentType not found"); ;
            document.Projects = await GetRelatedEntityByIdsAsync(_dbContext.Projects, createRequestModel.ProjectIds) ?? [];
            document.Meetings = await GetRelatedEntityByIdsAsync(_dbContext.Meetings, createRequestModel.MeetingIds) ?? [];

            var entry = await _dbContext.Documents.AddAsync(document);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Document>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not DocumentUpdateRequestModel updateRequestModel)
            return ResultModel<Document>.Failure(ErrorType.Forbidden, "Invalid request model");

        return await ServiceHelper.TryAsync<Document>(async () =>
        {
            var document = await _dbContext
                .Documents.Include(d => d.Projects)
                .Include(d => d.Type)
                .Include(d => d.Meetings)
                .FirstOrDefaultAsync(d => d.Id == updateRequestModel.Id);

            if (document == null)
                throw new KeyNotFoundException("Document not found");

            //only change metadata here, not the file itself, responsibility of fileService
            document.Name = updateRequestModel.Name?.Trim() ?? document.Name;
            document.DocumentUrl = updateRequestModel.DocumentUrl?.Trim() ?? document.DocumentUrl;
            document.ContentType = updateRequestModel.ContentType?.Trim() ?? document.ContentType;
            document.Description = updateRequestModel.Description?.Trim() ?? document.Description;
            document.UpdatedAt = DateTime.UtcNow;

            document.Type = await GetRelatedEntityByIdAsync(_dbContext.DocumentTypes, updateRequestModel.TypeId) ?? document.Type;
            document.Projects = await GetRelatedEntityByIdsAsync(_dbContext.Projects, updateRequestModel.ProjectIds) ?? document.Projects;
            document.Meetings = await GetRelatedEntityByIdsAsync(_dbContext.Meetings, updateRequestModel.MeetingIds) ?? document.Meetings;

            _dbContext.Documents.Update(document);
            await _dbContext.SaveChangesAsync();
            return document;
        });
    }
}
