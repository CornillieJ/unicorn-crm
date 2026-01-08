using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Base;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services;

public class CountriesService : BaseService<Country>, ICountriesService
{
    private readonly ApplicationDbContext _dbContext;

    public CountriesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Countries)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<Country> IncludeProperties(IQueryable<Country> dbSet)
    {
        return dbSet
            .Include(x => x.Organisations)
            .Include(x => x.Services)
            .Include(x => x.People)
            .AsSplitQuery();
    }

    public async Task<ResultModel<Country>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not CountryCreateRequestModel createRequestModel)
            return ResultModel<Country>.Failure(ErrorType.Forbidden, "Invalid Request Model");

        if (await DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<Country>.Failure(
                ErrorType.Conflict,
                "A country with this name or abbreviation already exists"
            );

        // Validate string properties
        if (createRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (createRequestModel.Abbreviation?.IsShorterThan(2) ?? true)
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Abbreviation must be at least 2 characters long"
            );

        if (IsAbbreviationTooLong(createRequestModel.Abbreviation))
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Abbreviation length cannot exceed 3 characters"
            );

        return await ServiceHelper.TryAsync<Country>(async () =>
        {
            var country = new Country()
            {
                Name = createRequestModel.Name?.Trim(),
                Abbreviation = createRequestModel.Abbreviation?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            var entry = await _dbContext.Countries.AddAsync(country);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Country>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not CountryUpdateRequestModel updateRequestModel)
            return ResultModel<Country>.Failure(ErrorType.Forbidden, "Invalid Request Model");

        if (await DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<Country>.Failure(
                ErrorType.Conflict,
                "A country with this name or abbreviation already exists"
            );

        // Validate string properties
        if (updateRequestModel.Name?.IsShorterThan(3) ?? true)
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Name must be at least 3 characters long"
            );

        if (updateRequestModel.Abbreviation?.IsShorterThan(2) ?? true)
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Abbreviation must be at least 2 characters long"
            );

        if (IsAbbreviationTooLong(updateRequestModel.Abbreviation))
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Abbreviation length cannot exceed 3 characters"
            );

        return await ServiceHelper.TryAsync<Country>(async () =>
        {
            var country = await _dbContext.Countries.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );
            if (country is null)
                throw new KeyNotFoundException("Country not found");

            country.Name = updateRequestModel.Name?.Trim() ?? country.Name;
            country.Abbreviation = updateRequestModel.Abbreviation?.Trim() ?? country.Abbreviation;
            country.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.Countries.Update(country);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private async Task<bool> DoesEntityAlreadyExist(CountryCreateRequestModel requestModel)
    {
        string name = requestModel.Name?.Trim();
        string abbreviation = requestModel.Abbreviation?.Trim();

        if (requestModel is CountryUpdateRequestModel updateRequestModel)
            return await _dbContext.Countries.AnyAsync(x =>
                (x.Name == name || x.Abbreviation == abbreviation) && x.Id != updateRequestModel.Id
            );

        return await _dbContext.Countries.AnyAsync(x =>
            x.Name == name || x.Abbreviation == abbreviation
        );
    }

    private static bool IsAbbreviationTooLong(string abbreviation)
    {
        return abbreviation?.Trim().Length > 3;
    }
}
