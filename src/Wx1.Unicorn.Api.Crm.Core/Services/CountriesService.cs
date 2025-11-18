using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class CountriesService : BaseService<Country>, ICountriesService
{
    public CountriesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Countries) { }

    protected override IQueryable<Country> IncludeProperties(IQueryable<Country> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<Country>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Country>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
