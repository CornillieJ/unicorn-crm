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

/*
 
 By inheriting from the BaseService the following methods are already set up with generics:
        GetAllAsync, GetByIdAsync, GetByIdsAsync, DeleteAsync, DoesEntityExistAsync
This baseService has methods that can be overwritten to configure what you want to include in Get methods.


(There is also a BaseServiceBareBones that only implements DeleteAsync and DoesEntityExitsAsync)
*/
public class LicensePlatesService : BaseService<LicensePlate>, ILicensePlatesService
{
    private readonly ApplicationDbContext _dbContext;

    public LicensePlatesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.LicensePlates)
    {
        _dbContext = dbContext;
    }

    /*
     If the property needs includes, you can override this method and specify your includes
                    This will set the includes for every query
    */
    protected override IQueryable<LicensePlate> IncludeProperties(IQueryable<LicensePlate> dbSet)
    {
        return dbSet.Include(l => l.People).Include(l => l.Departments).AsSplitQuery();
    }

    /*
    if the includes are different on a getall/getByIds/GetById then you can overwrite these methods separately
         
            protected override IQueryable<LicensePlate> IncludePropertiesByOne(IQueryable<LicensePlate> dbSet); //GetById
            protected override IQueryable<LicensePlate> IncludePropertiesBySome(IQueryable<LicensePlate> dbSet); //GetByIds
            protected override IQueryable<LicensePlate> IncludePropertiesByAll(IQueryable<LicensePlate> dbSet); //GetAll
    */

    public async Task<ResultModel<LicensePlate>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        //cast to specific createRequestModel and return failure if not correct
        //then we can use the newly create createRequestModel, NOT the parameter requestModel
        if (requestModel is not LicensePlateCreateRequestModel createRequestModel)
            return ResultModel<LicensePlate>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (DoesEntityAlreadyExist(createRequestModel))
            return ResultModel<LicensePlate>.Failure(
                ErrorType.Conflict,
                "License plate already exists"
            );

        // Validate string properties
        if (createRequestModel.Plate?.IsShorterThan(3) ?? true)
            return ResultModel<LicensePlate>.Failure(
                ErrorType.Validation,
                "License plate must be at least 3 characters long"
            );

        return await ServiceHelper.TryAsync<LicensePlate>(async () =>
        {
            //get navigation props (will probably have to update the requestModel here)
            var people = await _dbContext
                .People.Where(p => createRequestModel.PeopleIds.Contains(p.Id))
                .ToListAsync();
            var departments = await _dbContext
                .Departments.Where(d => createRequestModel.DepartmentIds.Contains(d.Id))
                .ToListAsync();

            //create the entity
            var licensePlate = new LicensePlate()
            {
                Plate = createRequestModel.Plate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                People = people ?? [],
                Departments = departments ?? [],
            };

            //Create in db
            var entry = await _dbContext.LicensePlates.AddAsync(licensePlate);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<LicensePlate>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        //cast to specific UPDATE requestModel and return failure if not correct
        //then we can use the newly create updateRequestModel, NOT the parameter requestModel
        if (requestModel is not LicensePlateUpdateRequestModel updateRequestModel)
            return ResultModel<LicensePlate>.Failure(ErrorType.Forbidden, "Invalid request model");

        if (DoesEntityAlreadyExist(updateRequestModel))
            return ResultModel<LicensePlate>.Failure(
                ErrorType.Conflict,
                "License plate already exists"
            );

        // Validate string properties
        if (updateRequestModel.Plate?.IsShorterThan(3) ?? true)
            return ResultModel<LicensePlate>.Failure(
                ErrorType.Validation,
                "License plate must be at least 3 characters long"
            );

        return await ServiceHelper.TryAsync<LicensePlate>(async () =>
        {
            //get navigation props (might have to update the requestModel here)
            var people = await _dbContext
                .People.Where(p => updateRequestModel.PeopleIds.Contains(p.Id))
                .ToListAsync();

            var departments = await _dbContext
                .Departments.Where(d => updateRequestModel.DepartmentIds.Contains(d.Id))
                .ToListAsync();

            //get the entity
            var licensePlate = await _dbContext.LicensePlates.FirstOrDefaultAsync(x =>
                x.Id == updateRequestModel.Id
            );

            //overwrite properties
            licensePlate.Plate = updateRequestModel.Plate;
            licensePlate.UpdatedAt = DateTime.UtcNow;
            if (people is not null)
            {
                licensePlate.People?.Clear();
                licensePlate.People = people;
            }
            if (departments is not null)
            {
                licensePlate.Departments?.Clear();
                licensePlate.Departments = departments ?? [];
            }

            //update in db
            var entry = _dbContext.LicensePlates.Update(licensePlate);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    private bool DoesEntityAlreadyExist(LicensePlateCreateRequestModel requestModel)
    {
        if (requestModel is LicensePlateUpdateRequestModel updateRequestModel)
            return _dbContext.LicensePlates.Any(x =>
                x.Plate == updateRequestModel.Plate && x.Id != updateRequestModel.Id
            );

        return _dbContext.LicensePlates.Any(x => x.Plate == requestModel.Plate);
    }
}
