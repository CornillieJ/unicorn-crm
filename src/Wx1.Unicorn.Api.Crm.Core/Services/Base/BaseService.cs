using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Base;

public class BaseService<T> : BaseServiceBareBones<T>
    where T : BaseEntity
{
    public BaseService(ApplicationDbContext dbContext, DbSet<T> dbSet)
        : base(dbContext, dbSet) { }

    /// <summary>
    /// Base Get ALL method. To update with specific includes, override protected IncludeProperties(IQueryable dbSet)
    /// </summary>
    /// <returns>ResultModel with all entities</returns>
    public async Task<ResultModel<IEnumerable<T>>> GetAllAsync()
    {
        return await ServiceHelper.TryAsync<IEnumerable<T>>(async () =>
            await IncludePropertiesForAll(DbSet).ToListAsync()
        );
    }

    /// <summary>
    /// Retrieves a single entity by its id
    /// </summary>
    /// <param name="id">The id of the entity to retrieve</param>
    /// <returns>ResultModel containing the entity if found</returns>
    public async Task<ResultModel<T>> GetByIdAsync(Guid id)
    {
        return await ServiceHelper.TryAsync<T>(async () =>
        {
            return await IncludePropertiesForSome(DbSet).FirstOrDefaultAsync(x => x.Id == id);
        });
    }

    /// <summary>
    /// Retrieves multiple entities by their ids
    /// </summary>
    /// <param name="ids">Collection of ids of the entities to retrieve</param>
    /// <returns>ResultModel containing the collection of entities matching the provided IDs</returns>
    public async Task<ResultModel<IEnumerable<T>>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        if (ids is null)
            return ResultModel<IEnumerable<T>>.Failure(ErrorType.Validation, "Invalid ids");

        return await ServiceHelper.TryAsync<IEnumerable<T>>(async () =>
            await IncludePropertiesForOne(DbSet).Where(t => ids.Contains(t.Id)).ToListAsync()
        );
    }

    /// <summary>
    /// Override this method to add includes to only GetAll
    /// Example:
    /// return dbSet.Include(x=>x.Documents)
    ///             .AsSplitQuery();
    /// </summary>
    /// <param name="dbSet">This is the base dbSet</param>
    /// <returns>The new query with includes</returns>
    protected virtual IQueryable<T> IncludePropertiesForAll(IQueryable<T> dbSet)
    {
        // By default same as IncludeProperties
        return IncludeProperties(dbSet);
    }

    /// <summary>
    /// Override this method to add includes to only GetByIds
    /// Example:
    /// return dbSet.Include(x=>x.Documents)
    ///             .AsSplitQuery();
    /// </summary>
    /// <param name="dbSet">This is the base dbSet</param>
    /// <returns>The new query with includes</returns>
    protected virtual IQueryable<T> IncludePropertiesForSome(IQueryable<T> dbSet)
    {
        // By default same as IncludeProperties
        return IncludeProperties(dbSet);
    }

    /// <summary>
    /// Override this method to add includes to only GetById
    /// Example:
    /// return dbSet.Include(x=>x.Documents)
    ///             .AsSplitQuery();
    /// </summary>
    /// <param name="dbSet">This is the base dbSet</param>
    /// <returns>The new query with includes</returns>
    protected virtual IQueryable<T> IncludePropertiesForOne(IQueryable<T> dbSet)
    {
        // By default same as IncludeProperties
        return IncludeProperties(dbSet);
    }

    /// <summary>
    /// Override this method to add includes to GetAll, GetById and GetByIds
    /// If you need specific includes instead override: IncludePropertiesForOne / For Some / For All
    /// Example:
    /// return dbSet.Include(x=>x.Documents)
    ///             .AsSplitQuery();
    /// </summary>
    /// <param name="dbSet">This is the base dbSet</param>
    /// <returns>The new query with includes</returns>
    protected virtual IQueryable<T> IncludeProperties(IQueryable<T> dbSet)
    {
        // By default, no includes
        return dbSet;
    }
}
