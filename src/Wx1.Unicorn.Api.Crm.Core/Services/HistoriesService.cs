using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class HistoriesService : BaseService<History>, IHistoriesService
{
    private readonly ApplicationDbContext _dbContext;
    public IHistoryTypesService HistoryTypes { get; set; }

    public HistoriesService(ApplicationDbContext dbContext, IHistoryTypesService historyTypes)
        : base(dbContext, dbContext.Histories)
    {
        HistoryTypes = historyTypes;
    }

    protected override IQueryable<History> IncludeProperties(IQueryable<History> dbSet)
    {
        return dbSet.Include(h => h.Person).Include(h => h.HistoryType).AsSplitQuery();
    }

    public Task<ResultModel<History>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<History>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
