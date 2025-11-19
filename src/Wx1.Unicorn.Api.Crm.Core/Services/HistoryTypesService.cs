using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class HistoryTypesService : BaseService<HistoryType>, IHistoryTypesService
{
    public HistoryTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.HistoryTypes) { }

    protected override IQueryable<HistoryType> IncludeProperties(IQueryable<HistoryType> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<HistoryType>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<HistoryType>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
