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

public class RelationsService : BaseService<Relation>, IRelationsService
{
    private readonly ApplicationDbContext _dbContext;

    public RelationsService(ApplicationDbContext dbContext)
        : base(dbContext, dbContext.Relations)
    {
        _dbContext = dbContext;
    }

    protected override IQueryable<Relation> IncludeProperties(IQueryable<Relation> dbSet)
    {
        return dbSet.Include(r => r.Person1).Include(r => r.Person2).AsSplitQuery();
    }

    public async Task<ResultModel<Relation>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        if (requestModel is not RelationCreateRequestModel createRequestModel)
            return ResultModel<Relation>.Failure(ErrorType.Forbidden, "Invalid request model");

        return await ServiceHelper.TryAsync<Relation>(async () =>
        {
            var person1 = await _dbContext.People.FindAsync(createRequestModel.Person1Id);
            var person2 = await _dbContext.People.FindAsync(createRequestModel.Person2Id);

            if (person1 == null)
                throw new KeyNotFoundException("Person 1 not found");
            if (person2 == null)
                throw new KeyNotFoundException("Person 2 not found");

            var relation = new Relation()
            {
                Person1Id = person1.Id,
                Person2Id = person2.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var entry = await _dbContext.Relations.AddAsync(relation);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<Relation>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        if (requestModel is not RelationUpdateRequestModel updateRequestModel)
            return ResultModel<Relation>.Failure(ErrorType.Forbidden, "Invalid request model");

        return await ServiceHelper.TryAsync<Relation>(async () =>
        {
            var relation = await _dbContext
                .Relations.Include(r => r.Person1)
                .Include(r => r.Person2)
                .FirstOrDefaultAsync(r => r.Id == updateRequestModel.Id);

            if (relation == null)
                throw new KeyNotFoundException("Relation not found");

            var person1 = await _dbContext.People.FindAsync(updateRequestModel.Person1Id);
            var person2 = await _dbContext.People.FindAsync(updateRequestModel.Person2Id);

            if (person1 == null)
                throw new KeyNotFoundException("Person 1 not found");
            if (person2 == null)
                throw new KeyNotFoundException("Person 2 not found");

            relation.Person1Id = person1.Id;
            relation.Person2Id = person2.Id;
            relation.UpdatedAt = DateTime.UtcNow;

            var entry = _dbContext.Relations.Update(relation);
            await _dbContext.SaveChangesAsync();
            return entry.Entity;
        });
    }

    public async Task<ResultModel<IEnumerable<Relation>>> GetAllRelationsBetweenPeopleAsync(
        Guid person1Id,
        Guid person2Id
    )
    {
        return await ServiceHelper.TryAsync<IEnumerable<Relation>>(async () =>
        {
            return await IncludePropertiesForAll(DbSet)
                .Where(r =>
                    r.Person1Id == person1Id && r.Person2Id == person2Id
                    || r.Person1Id == person2Id && r.Person2Id == person1Id
                )
                .ToListAsync();
        });
    }
}
