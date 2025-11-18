using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class DocumentsService : BaseService<Document>, IDocumentsService
{
    public IDocumentTypesService DocumentTypesService { get; }
    public IDocumentTypesService Types { get; set; }
    public DocumentsService(ApplicationDbContext dbContext, IDocumentTypesService documentTypesService) : base(dbContext, dbContext.Documents)
    {
        DocumentTypesService = documentTypesService;
    }
    
    protected override IQueryable<Document> IncludeProperties(IQueryable<Document> dbSet)
    {
        return dbSet;
    }
    
    public Task<ResultModel<Document>> CreateNewAsync(ICreateRequestModel requestModel) => throw new NotImplementedException();
    public Task<ResultModel<Document>> UpdateAsync(IUpdateRequestModel requestModel) => throw new NotImplementedException();
    public Task<ResultModel<IEnumerable<Document>>> GetByTypeIdAsync(Guid typeId) => throw new NotImplementedException();
    public Task<ResultModel<IEnumerable<Document>>> GetByTypeIdsAsync(IEnumerable<Guid> typeIds) => throw new NotImplementedException();
    public Task<ResultModel<IEnumerable<Document>>> GetByPersonIdAsync(Guid personId) => throw new NotImplementedException();
}
