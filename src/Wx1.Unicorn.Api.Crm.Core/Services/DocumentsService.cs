using Microsoft.AspNetCore.Http;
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

public class DocumentsService : BaseService<Document>, IDocumentsService
{
    private readonly ApplicationDbContext _dbContext;
    public IDocumentTypesService Types { get; set; }

    public DocumentsService(
        ApplicationDbContext dbContext,
        IDocumentTypesService documentTypesService
    )
        : base(dbContext, dbContext.Documents)
    {
        _dbContext = dbContext;
        Types = documentTypesService;
    }

    protected override IQueryable<Document> IncludeProperties(IQueryable<Document> dbSet)
    {
        return dbSet.Include(d => d.Person).Include(d => d.Type).AsSplitQuery();
    }

    public async Task<ResultModel<Document>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not DocumentCreateRequestModel createRequestModel)
            return ResultModel<Document>.Failure(ErrorType.Forbidden, "Invalid request model");

        // Validate string properties
        if (createRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createRequestModel.DocumentUrl?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Document URL must be at least 3 characters long"
            );

        if (createRequestModel.ContentType?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Content type must be at least 3 characters long"
            );

        if (createRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<Document>(async () =>
        {
            var person = await _dbContext.People.FindAsync(createRequestModel.PersonId);
            var documentType = await _dbContext.DocumentTypes.FindAsync(createRequestModel.TypeId);

            if (person == null || documentType == null)
                throw new KeyNotFoundException("Person or DocumentType not found");

            var document = new Document()
            {
                DocumentUrl = createRequestModel.DocumentUrl?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                Name = createRequestModel.Name?.Trim(),
                ContentType = createRequestModel.ContentType?.Trim(),
                PersonId = person.Id,
                TypeId = documentType.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Documents.AddAsync(document);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Document>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not DocumentUpdateRequestModel updateRequestModel)
            return ResultModel<Document>.Failure(ErrorType.Forbidden, "Invalid request model");

        // Validate string properties
        if (updateRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateRequestModel.DocumentUrl?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Document URL must be at least 3 characters long"
            );

        if (updateRequestModel.ContentType?.IsShorterThan(3) ?? true)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Content type must be at least 3 characters long"
            );

        if (updateRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Document>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<Document>(async () =>
        {
            var document = await _dbContext
                .Documents.Include(d => d.Person)
                .Include(d => d.Type)
                .FirstOrDefaultAsync(d => d.Id == updateRequestModel.Id);

            if (document == null)
                throw new KeyNotFoundException("Document not found");

            var person = await _dbContext.People.FindAsync(updateRequestModel.PersonId);
            var documentType = await _dbContext.DocumentTypes.FindAsync(updateRequestModel.TypeId);

            if (person == null || documentType == null)
                throw new KeyNotFoundException("Person or DocumentType not found");

            //only change metadata here, not the file itself, responsibility of fileService
            document.Description = updateRequestModel.Description?.Trim()?? document.Description ;
            document.Name = updateRequestModel.Name?.Trim() ?? document.Name;
            document.PersonId = person.Id;
            document.TypeId = documentType.Id;
            document.UpdatedAt = DateTime.UtcNow;

            _dbContext.Documents.Update(document);
            await _dbContext.SaveChangesAsync();
            return document;
        });
    }

    public async Task<ResultModel<IEnumerable<Document>>> GetByTypeIdAsync(Guid typeId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Document>>(async () =>
            await _dbContext
                .Documents.Where(d => d.TypeId == typeId)
                .Include(d => d.Person)
                .Include(d => d.Type)
                .ToListAsync()
        );
    }

    public async Task<ResultModel<IEnumerable<Document>>> GetByTypeIdsAsync(
        IEnumerable<Guid> typeIds
    )
    {
        var ids = typeIds as Guid[] ?? typeIds.ToArray();

        if (ids.Length == 0)
            return ResultModel<IEnumerable<Document>>.Failure(
                ErrorType.Validation,
                "Type IDs cannot be empty"
            );

        return await ServiceHelper.TryAsync<IEnumerable<Document>>(async () =>
            await _dbContext
                .Documents.Where(d => ids.Contains(d.TypeId))
                .Include(d => d.Person)
                .Include(d => d.Type)
                .ToListAsync()
        );
    }

    public async Task<ResultModel<IEnumerable<Document>>> GetByPersonIdAsync(Guid personId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Document>>(async () =>
            await _dbContext.Documents.Where(d => d.PersonId == personId).ToListAsync()
        );
    }
}
