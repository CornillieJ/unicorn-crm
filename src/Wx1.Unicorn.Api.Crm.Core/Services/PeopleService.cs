using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class PeopleService : BaseService<Person>, IPeopleService
{
    public IPositionsService Positions { get; set; }
    public IRelationsService Relations { get; set; }
    public IInsightsService Insights { get; set; }
    public IDocumentsService Documents { get; set; }
    public IHistoriesService Histories { get; set; }
    public IClearanceLevelService ClearanceLevels { get; set; }

    public PeopleService(ApplicationDbContext dbContext, IRelationsService relations)
        : base(dbContext, dbContext.People)
    {
        Relations = relations;
    }

    public Task<ResultModel<Person>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Person>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
