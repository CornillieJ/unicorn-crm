using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IDocumentsService : IHasCrud<Document>
    {
        public IDocumentTypesService Types { get; set; }
        Task<ResultModel<IEnumerable<Document>>> GetByTypeIdAsync(Guid typeId);
        Task<ResultModel<IEnumerable<Document>>> GetByTypesIdsAsync(IEnumerable<Guid> typeIds);
        Task<ResultModel<IEnumerable<Document>>> GetByPersonIdAsync(Guid personId);
    }
}
