using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class OrganisationTypesService : BaseService<OrganisationType>, IOrganisationTypesService
{
    public OrganisationTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.OrganisationTypes) { }

    protected override IQueryable<OrganisationType> IncludeProperties(
        IQueryable<OrganisationType> dbSet
    )
    {
        return dbSet;
    }

    public Task<ResultModel<OrganisationType>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<OrganisationType>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
}
