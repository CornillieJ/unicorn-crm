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

//If there are no includes needed we can use BaseServiceWithoutIncludes, this already has GetAll, GetById, Delete, DoesExist and even a GetByIds
//If there are includes needed we can use the BaseService, this gives Delete and DoesExist because both are just ID based
public class LicensePlatesService : BaseService<LicensePlate>, ILicensePlatesService
{
    private readonly ApplicationDbContext _dbContext;

    public LicensePlatesService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.LicensePlates)
    {
        _dbContext = dbContext;
    }

    public async Task<ResultModel<IEnumerable<LicensePlate>>> GetAllAsync()
    {
        return await ServiceHelper.TryAsync<IEnumerable<LicensePlate>>(async () =>
            await _dbContext
                .LicensePlates.Include(l => l.Departments)
                .Include(l => l.People)
                .AsSplitQuery()
                .ToListAsync()
        );
    }

    public async Task<ResultModel<LicensePlate>> GetByIdAsync(Guid id)
    {
        return await ServiceHelper.TryAsync<LicensePlate>(async () =>
        {
            return await _dbContext
                .LicensePlates.Include(l => l.Departments)
                .Include(l => l.People)
                .FirstOrDefaultAsync(x => x.Id == id);
        });
    }

    public async Task<ResultModel<LicensePlate>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        //cast to specific createrequestModel and return failure if not correct
        if (requestModel is not LicensePlateCreateRequestModel createRequestModel)
            return ResultModel<LicensePlate>.Failure(ErrorType.Forbidden, "Invalid request model");

        //from here we can use the createRequestModel we just casted to (NO LONGER the requestModel)
        return await ServiceHelper.TryAsync<LicensePlate>(async () =>
        {
            //get navigation props (will probably have to update the requestModel here)
            var people = await _dbContext
                .People.Where(p => createRequestModel.PeopleIds.Contains(p.Id))
                .ToListAsync();
            var departments = await _dbContext
                .Departments.Where(d => createRequestModel.DepartmentIds.Contains(d.Id))
                .ToListAsync();

            var licensePlate = new LicensePlate()
            {
                Plate = createRequestModel.Plate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                People = people ?? [],
                Departments = departments ?? [],
            };

            var entry = await _dbContext.LicensePlates.AddAsync(licensePlate);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<LicensePlate>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        //cast to specific UPDATE requestModel and return failure if not correct
        if (requestModel is not LicensePlateUpdateRequestModel updateRequestModel)
            return ResultModel<LicensePlate>.Failure(ErrorType.Forbidden, "Invalid request model");

        //from here we can use the updateRequestModel we just casted to (NO LONGER the requestModel)
        return await ServiceHelper.TryAsync<LicensePlate>(async () =>
        {
            //get navigation props (might have to update the requestModel here)
            var people = await _dbContext
                .People.Where(p => updateRequestModel.PeopleIds.Contains(p.Id))
                .ToListAsync();
            var departments = await _dbContext
                .Departments.Where(d => updateRequestModel.DepartmentIds.Contains(d.Id))
                .ToListAsync();

            var licensePlate = new LicensePlate()
            {
                Plate = updateRequestModel.Plate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                People = people ?? [],
                Departments = departments ?? [],
            };

            var entry = await _dbContext.LicensePlates.AddAsync(licensePlate);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }
}
