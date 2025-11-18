using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class OrganisationsService : BaseService<Organisation>, IOrganisationsService
{
    public IOrganisationTypesService Types { get; }

    public OrganisationsService(
        ApplicationDbContext dbContext,
        IOrganisationTypesService organisationTypes
    )
        : base(dbContext, dbContext.Organisations)
    {
        Types = organisationTypes;
    }

    protected override IQueryable<Organisation> IncludeProperties(IQueryable<Organisation> dbSet)
    {
        return dbSet;
    }

    public Task<ResultModel<Organisation>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<Organisation>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();

    public Task<ResultModel<IEnumerable<Organisation>>> GetOrganisationsByOrganisationTypeIdAsync(
        Guid organisationTypeId
    ) => throw new NotImplementedException();
}
