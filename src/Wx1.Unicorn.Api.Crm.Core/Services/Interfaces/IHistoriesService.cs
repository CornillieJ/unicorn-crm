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
    public interface IHistoriesService : IHasCrud<History>
    {
        public IHistoryTypesService HistoryTypes { get; set; }
        Task<ResultModel<IEnumerable<History>>> GetByTypeIdAsync(Guid typeId);
        Task<ResultModel<IEnumerable<History>>> GetByTypeIdsAsync(IEnumerable<Guid> typeIds);
    }
}
