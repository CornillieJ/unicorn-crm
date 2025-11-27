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

public class OrganisationsService : BaseService<Organisation>, IOrganisationsService
{
    private readonly ApplicationDbContext _dbContext;

    public IOrganisationTypesService Types { get; }

    public OrganisationsService(
        ApplicationDbContext dbContext,
        IOrganisationTypesService organisationTypes
    )
        : base(dbContext, dbContext.Organisations)
    {
        _dbContext = dbContext;
        Types = organisationTypes;
    }

    protected override IQueryable<Organisation> IncludeProperties(IQueryable<Organisation> dbSet)
    {
        return dbSet
            .Include(o => o.Departments)
            .Include(o => o.Type)
            .Include(o => o.Country)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Organisation>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not OrganisationCreateRequestModel createRequestModel)
            return ResultModel<Organisation>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Organisation>.Failure(
                ErrorType.Conflict,
                "An organisation with this name already exists"
            );

        return await ServiceHelper.TryAsync<Organisation>(async () =>
        {
            var organisationType = await Types.GetByIdAsync(createRequestModel.TypeId);
            var country = await _dbContext.Countries.FindAsync(createRequestModel.CountryId);
            
            if (organisationType == null || country == null)
                throw new KeyNotFoundException("OrganisationType or country not found");
            
            var organisation = new Organisation()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                TypeId = createRequestModel.TypeId,
                CountryId = createRequestModel.CountryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Organisations.AddAsync(organisation);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Organisation>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not OrganisationUpdateRequestModel updateRequestModel)
            return ResultModel<Organisation>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Organisation>.Failure(
                ErrorType.Conflict,
                "An organisation with this name already exists"
            );

        return await ServiceHelper.TryAsync<Organisation>(async () =>
        {
            var organisation = await _dbContext.Organisations.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );

            if (organisation == null)
                throw new KeyNotFoundException();
            var organisationType = await Types.GetByIdAsync(updateRequestModel.TypeId);
            var country = await _dbContext.Countries.FindAsync(updateRequestModel.CountryId);
            if (organisationType == null || country == null)
                throw new KeyNotFoundException("OrganisationType or country not found");

            organisation.Name = updateRequestModel.Name?.Trim();
            organisation.Description = updateRequestModel.Description?.Trim();
            organisation.TypeId = updateRequestModel.TypeId;
            organisation.CountryId = updateRequestModel.CountryId;
            organisation.UpdatedAt = DateTime.UtcNow;
            //Updating departments is responsibility of Department update

            var entry = _dbContext.Organisations.Update(organisation);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<
        ResultModel<IEnumerable<Organisation>>
    > GetOrganisationsByOrganisationTypeIdAsync(Guid organisationTypeId)
    {
        return await ServiceHelper.TryAsync<IEnumerable<Organisation>>(async () =>
        {
            var organisationType = await Types.GetByIdAsync(organisationTypeId);
            if (organisationType == null)
                throw new KeyNotFoundException("OrganisationType not found");
            
            var organisations = await IncludeProperties(_dbContext.Organisations)
                .Where(o => o.TypeId == organisationTypeId)
                .ToListAsync();
            return organisations;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(OrganisationCreateRequestModel requestModel)
    {
        if (requestModel is OrganisationUpdateRequestModel updateRequestModel)
            return await _dbContext.Organisations.AnyAsync(x =>
                x.Name == updateRequestModel.Name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Organisations.AnyAsync(x => x.Name == requestModel.Name);
    }
}
