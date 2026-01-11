using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface IPeopleService : IHasCrud<Person>
    {
        public IPositionsService Positions { get; set; }
        public IRelationsService Relations { get; set; }
        public IInsightsService Insights { get; set; }
        public IDocumentsService Documents { get; set; }
        public IHistoriesService Histories { get; set; }
        public IClearanceLevelService ClearanceLevels { get; set; }
        Task<ResultModel<IEnumerable<Person>>> GetByOrganisationId(Guid id);
    }
}
