using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class DocumentsService : BaseService<Document>, IDocumentsService
{
    public IDocumentTypesService Types { get; }

    public DocumentsService(ApplicationDbContext dbContext, IDocumentTypesService documentTypes)
        : base(dbContext, dbContext.Documents)
    {
        Types = documentTypes;
    }

    public Task<ResultModel<Document>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }

    public Task<ResultModel<Document>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
}
