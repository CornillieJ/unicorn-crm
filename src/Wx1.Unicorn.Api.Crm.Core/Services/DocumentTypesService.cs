using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class DocumentTypesService : BaseService<DocumentType>, IDocumentTypesService
{
    public DocumentTypesService(ApplicationDbContext dbContext) : base(dbContext, dbContext.DocumentTypes) {}
    
    protected override IQueryable<DocumentType> IncludeProperties(IQueryable<DocumentType> dbSet)
    {
        return dbSet;
    }
    
    public Task<ResultModel<DocumentType>> CreateNewAsync(ICreateRequestModel requestModel) => throw new NotImplementedException();
    public Task<ResultModel<DocumentType>> UpdateAsync(IUpdateRequestModel requestModel) => throw new NotImplementedException();
}
