using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class ServicesService : BaseService<Service>, IServicesService
{
    public ServicesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Services) { }

    protected override IQueryable<Service> IncludeProperties(IQueryable<Service> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<Service>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Service>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
