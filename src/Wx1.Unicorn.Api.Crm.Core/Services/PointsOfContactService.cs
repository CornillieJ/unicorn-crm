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

public class PointsOfContactService : BaseService<PointOfContact>, IPointsOfContactService
{
    private readonly ApplicationDbContext _dbContext;

    public PointsOfContactService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.PointsOfContact)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<PointOfContact> IncludeProperties(
        IQueryable<PointOfContact> dbSet
    )
    {
        return dbSet.Include(poc => poc.Department).Include(poc => poc.Person);
    }

    public async Task<ResultModel<PointOfContact>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not PointOfContactCreateRequestModel createRequestModel)
            return ResultModel<PointOfContact>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        return await ServiceHelper.TryAsync<PointOfContact>(async () =>
        {
            // Check related entities
            if (
                createRequestModel.PersonId is not null
                && createRequestModel.PersonId != Guid.Empty
            ) //Check person only if provided
                _ = await GetRelatedEntityByIdAsync(
                    _dbContext.People,
                    createRequestModel.PersonId ?? Guid.Empty
                );
            var department = await GetRelatedEntityByIdAsync(
                _dbContext.Departments,
                createRequestModel.DepartmentId
            );

            if (department == null)
                ResultModel<PointOfContact>.Failure(ErrorType.NotFound, "Department not found");

            var poc = new PointOfContact()
            {
                Name = createRequestModel.Name?.Trim(),
                EmailAddress = createRequestModel.EmailAddress?.Trim(),
                Phone = createRequestModel.Phone?.Trim(),
                Mobile = createRequestModel.Mobile?.Trim(),
                DepartmentId = createRequestModel.DepartmentId,
                PersonId = createRequestModel.PersonId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.PointsOfContact.AddAsync(poc);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<PointOfContact>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not PointOfContactUpdateRequestModel updateRequestModel)
            return ResultModel<PointOfContact>.Failure(
                ErrorType.Forbidden,
                "Invalid request model"
            );

        return await ServiceHelper.TryAsync<PointOfContact>(async () =>
        {
            var poc = await _dbContext
                .PointsOfContact.Include(poc => poc.Person)
                .Include(poc => poc.Department)
                .FirstOrDefaultAsync(poc => poc.Id == updateRequestModel.Id);

            if (poc == null)
                ResultModel<PointOfContact>.Failure(ErrorType.NotFound, "PointOfContact not found");

            Person person = new Person();

            // Check related entities
            if (
                updateRequestModel.PersonId is not null
                && updateRequestModel.PersonId != Guid.Empty
            ) //Check person only if provided
            {
                person = await GetRelatedEntityByIdAsync(
                    _dbContext.People,
                    updateRequestModel.PersonId ?? Guid.Empty
                );
            }
            var department = await GetRelatedEntityByIdAsync(
                _dbContext.Departments,
                updateRequestModel.DepartmentId
            );

            if (department == null)
                ResultModel<PointOfContact>.Failure(ErrorType.NotFound, "Department not found");

            poc.Name = updateRequestModel.Name?.Trim();
            poc.EmailAddress = updateRequestModel.EmailAddress?.Trim();
            poc.Phone = updateRequestModel.Phone?.Trim();
            poc.Mobile = updateRequestModel.Mobile?.Trim();
            poc.PersonId = person.Id;
            poc.DepartmentId = department.Id;
            poc.UpdatedAt = DateTime.UtcNow;

            _dbContext.PointsOfContact.Update(poc);
            await _dbContext.SaveChangesAsync();
            return poc;
        });
    }

    public async Task<ResultModel<IEnumerable<PointOfContact>>> GetByDepartmentIdAsync(
        Guid departmentId
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<PointOfContact>>(async () =>
            await _dbContext
                .PointsOfContact.Where(poc => poc.DepartmentId == departmentId)
                .Include(d => d.Person)
                .Include(d => d.Department)
                .ToListAsync()
        );
    }

    public async Task<ResultModel<IEnumerable<PointOfContact>>> GetByDepartmentIdsAsync(
        IEnumerable<Guid> departmentIds
    )
    {
        var ids = departmentIds as Guid[] ?? departmentIds.ToArray();

        if (ids.Length == 0)
            return ResultModel<IEnumerable<PointOfContact>>.Failure(
                ErrorType.Validation,
                "Department IDs cannot be empty"
            );

        return await ServiceHelper.TryAsync<IEnumerable<PointOfContact>>(async () =>
            await _dbContext
                .PointsOfContact.Where(d => ids.Contains(d.DepartmentId))
                .Include(d => d.Person)
                .Include(d => d.Department)
                .ToListAsync()
        );
    }
}
