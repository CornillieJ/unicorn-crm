using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Services;

public class PeopleService : BaseService<Person>, IPeopleService
{
    public IPositionsService Positions { get; set; }
    public IRelationsService Relations { get; set; }
    public IInsightsService Insights { get; set; }
    public IDocumentsService Documents { get; set; }
    public IHistoriesService Histories { get; set; }
    public IClearanceLevelService ClearanceLevels { get; set; }

    public PeopleService(ApplicationDbContext dbContext, IDocumentsService documents)
        : base(dbContext, dbContext.People)
    {
        Documents = documents;
    }

    public Task<ResultModel<Person>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Person>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
