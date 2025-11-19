using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            return dbSet.Include(x => x.Organisations)
                        .Include(x => x.Services)
                        .Include(x => x.People)
                        .AsSplitQuery();
        }

        public async Task<ResultModel<Country>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            if (requestModel is not CountryCreateRequestModel createRequestModel)
                return ResultModel<Country>.Failure(ErrorType.Forbidden, "Invalid Request Model");
            
            if (DoesEntityAlreadyExist(createRequestModel))
                return ResultModel<Country>.Failure(
                    ErrorType.Conflict,
                    "A country with this name already exists"
                );
        if(CheckAbreviatonLength(createRequestModel.Abbreviation))
            return ResultModel<Country>.Failure(
                ErrorType.Validation,
                "Abbreviation length cannot exceed 3 characters"
            );

            return await ServiceHelper.TryAsync<Country>(async () =>
            {
                var country = new Country()
                {
                    Name = createRequestModel.Name,
                    Abbreviation = createRequestModel.Abbreviation,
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
            if (DoesEntityAlreadyExist(updateRequestModel))
                return ResultModel<Country>.Failure(
                    ErrorType.Conflict,
                    "A country with this name already exists"
                );
        if (CheckAbreviatonLength(updateRequestModel.Abbreviation))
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

                country.Name = updateRequestModel.Name;
                country.Abbreviation = updateRequestModel.Abbreviation;
                country.UpdatedAt = DateTime.UtcNow;

                var entry = _dbContext.Countries.Update(country);
                await _dbContext.SaveChangesAsync();
                return entry.Entity;
            });
    }

    public Task<ResultModel<Country>> CreateNewAsync(ICreateRequestModel requestModel) =>
        throw new NotImplementedException();
        private bool DoesEntityAlreadyExist(CountryCreateRequestModel requestModel)
        {
            if (requestModel is CountryUpdateRequestModel updateRequestModel)
                return _dbContext.Countries.Any(x =>
                    x.Name == updateRequestModel.Name && x.Abbreviation == updateRequestModel.Abbreviation && x.Id != updateRequestModel.Id
                );

    public Task<ResultModel<Country>> UpdateAsync(IUpdateRequestModel requestModel) =>
        throw new NotImplementedException();
            return _dbContext.Countries.Any(x => x.Name == requestModel.Name);
        }

    private bool CheckAbreviatonLength(string abbreviation)
    {
        return abbreviation.Length > 3;
    }

}
