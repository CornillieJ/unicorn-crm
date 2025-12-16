using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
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

        // Validate string properties
        if (createRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Organisation>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Organisation>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<Organisation>(async () =>
        {
            // Check related entities
            var type = await GetRelatedEntityByIdAsync(
                _dbContext.OrganisationTypes,
                createRequestModel.TypeId
            );
            var departments = await GetRelatedEntityByIdsAsync(
                _dbContext.Departments,
                createRequestModel.DepartmentIds
            );
            if (
                createRequestModel.CountryId is not null
                && createRequestModel.CountryId != Guid.Empty
            ) //Check country only if provided
                _ = await GetRelatedEntityByIdAsync(
                    _dbContext.Countries,
                    createRequestModel.CountryId ?? Guid.Empty
                );

            var organisation = new Organisation()
            {
                Name = createRequestModel.Name?.Trim(),
                Description = createRequestModel.Description?.Trim(),
                TypeId = createRequestModel.TypeId,
                CountryId = createRequestModel.CountryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Departments = departments ?? [],
            };

            if (createRequestModel.CountryId is not null) //Country is optional
                organisation.CountryId = createRequestModel.CountryId;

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

        // Validate string properties
        if (updateRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Organisation>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateRequestModel.Description?.IsShorterThan(3) ?? false)
            return ResultModel<Organisation>.Failure(
                ErrorType.Validation,
                "Description must be at least 3 characters long or null"
            );

        return await ServiceHelper.TryAsync<Organisation>(async () =>
        {
            var organisation = await _dbContext.Organisations.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );
            if (organisation == null)
                throw new KeyNotFoundException("Organisation not found");

            // Check related entities
            var type = await GetRelatedEntityByIdAsync(
                _dbContext.OrganisationTypes,
                updateRequestModel.TypeId
            );
            var departments = await GetRelatedEntityByIdsAsync(
                _dbContext.Departments,
                updateRequestModel.DepartmentIds
            );
            if (
                updateRequestModel.CountryId is not null
                && updateRequestModel.CountryId != Guid.Empty
            ) //Check country only if provided
                _ = await GetRelatedEntityByIdAsync(
                    _dbContext.Countries,
                    updateRequestModel.CountryId ?? Guid.Empty
                );

            organisation.Name = updateRequestModel.Name?.Trim() ?? organisation.Name;
            organisation.Description =
                updateRequestModel.Description?.Trim() ?? organisation.Description;
            organisation.TypeId = type.Id;
            organisation.UpdatedAt = DateTime.UtcNow;
            organisation.CountryId = updateRequestModel.CountryId; //overwrite countryId even if it is null (remove country association)

            if (departments is not null)
                organisation.Departments = departments;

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
            var typeResult = await Types.GetByIdAsync(organisationTypeId);
            if (!typeResult.IsSuccess)
                throw new KeyNotFoundException("OrganisationType not found");

            var organisations = await IncludeProperties(_dbContext.Organisations)
                .Where(o => o.TypeId == organisationTypeId)
                .ToListAsync();
            return organisations;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(OrganisationCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim() ?? string.Empty;
        if (requestModel is OrganisationUpdateRequestModel updateRequestModel)
            return await _dbContext.Organisations.AnyAsync(x =>
                x.Name == name && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Organisations.AnyAsync(x => x.Name == name);
    }
}
