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

public class DocumentTypesService : BaseService<DocumentType>, IDocumentTypesService
{
    private readonly ApplicationDbContext _dbContext;

    public DocumentTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.DocumentTypes)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<DocumentType> IncludeProperties(IQueryable<DocumentType> dbSet)
    {
        return dbSet.Include(t => t.Documents);
    }

    public async Task<ResultModel<DocumentType>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not DocumentTypeCreateRequestModel createModel)
            return ResultModel<DocumentType>.Failure(ErrorType.Validation, "Invalid request model");

        if (await DoesEntityAlreadyExistAsync(createModel))
            return ResultModel<DocumentType>.Failure(ErrorType.Conflict, "Name already exists");

        // Validate string properties
        if (createModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<DocumentType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<DocumentType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<DocumentType>(async () =>
        {
            var documentType = new DocumentType
            {
                Name = createModel.Name?.Trim(),
                Description = createModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.DocumentTypes.AddAsync(documentType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<DocumentType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not DocumentTypeUpdateRequestModel updateModel)
            return ResultModel<DocumentType>.Failure(ErrorType.Validation, "Invalid request model");

        if (await DoesEntityAlreadyExistAsync(updateModel))
            return ResultModel<DocumentType>.Failure(ErrorType.Conflict, "Name already exists");

        // Validate string properties
        if (updateModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<DocumentType>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<DocumentType>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<DocumentType>(async () =>
        {
            var documentType = await _dbContext.DocumentTypes.FirstOrDefaultAsync(dt =>
                dt.Id == updateModel.Id
            );

            if (documentType == null)
                throw new KeyNotFoundException("Document type not found");

            documentType.Name = updateModel.Name?.Trim() ?? documentType.Name;
            documentType.Description = updateModel.Description?.Trim() ?? documentType.Description;
            documentType.UpdatedAt = DateTime.UtcNow;

            _dbContext.DocumentTypes.Update(documentType);
            await _dbContext.SaveChangesAsync();
            return documentType;
        });
    }

    private async Task<bool> DoesEntityAlreadyExistAsync(
        DocumentTypeCreateRequestModel requestModel
    )
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;

        if (requestModel is DocumentTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.DocumentTypes.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.DocumentTypes.AnyAsync(x => x.Name == name);
    }
}
