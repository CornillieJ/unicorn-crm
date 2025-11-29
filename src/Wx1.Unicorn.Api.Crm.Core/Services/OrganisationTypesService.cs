using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class OrganisationTypesService : BaseService<OrganisationType>, IOrganisationTypesService
{
    private readonly ApplicationDbContext _dbContext;

    public OrganisationTypesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.OrganisationTypes)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<OrganisationType> IncludeProperties(
        IQueryable<OrganisationType> dbSet
    )
    {
        return dbSet.Include(ot => ot.Organisations);
    }

    public async Task<ResultModel<OrganisationType>> CreateNewAsync(
        ICreateRequestModel requestModel
    )
    {
        if (requestModel is not OrganisationTypeCreateRequestModel createRequestModel)
            return ResultModel<OrganisationType>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<OrganisationType>.Failure(
                ErrorType.Conflict,
                "An organisationtype with this name already exists"
            );

        return await ServiceHelper.TryAsync<OrganisationType>(async () =>
        {
            var organisationType = new OrganisationType()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.OrganisationTypes.AddAsync(organisationType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<OrganisationType>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not OrganisationTypeUpdateRequestModel updateRequestModel)
            return ResultModel<OrganisationType>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<OrganisationType>.Failure(
                ErrorType.Conflict,
                "An organisationtype with this name already exists"
            );

        return await ServiceHelper.TryAsync<OrganisationType>(async () =>
        {
            var organisationType = await _dbContext.OrganisationTypes.FirstOrDefaultAsync(ot =>
                ot.Id == updateRequestModel.Id
            );

            if (organisationType == null)
                throw new KeyNotFoundException();

            organisationType.Name = updateRequestModel.Name?.Trim();
            organisationType.Description = updateRequestModel.Description?.Trim();
            organisationType.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.OrganisationTypes.Update(organisationType);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(OrganisationTypeCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        if (requestModel is OrganisationTypeUpdateRequestModel updateRequestModel)
            return await _dbContext.OrganisationTypes.AnyAsync(ot =>
                ot.Name == name && ot.Id != updateRequestModel.Id
            );

        return await _dbContext.OrganisationTypes.AnyAsync(ot => ot.Name == name);
    }
}
