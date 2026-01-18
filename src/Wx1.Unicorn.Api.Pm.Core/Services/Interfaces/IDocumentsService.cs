using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services.Interfaces
{
    public interface IDocumentsService : IHasCrud<Document>
    {
        public IDocumentTypesService Types { get; }

        Task<ResultModel<IEnumerable<Document>>> GetByTypeIdsAsync(IEnumerable<Guid> typeIds);
    }
}
