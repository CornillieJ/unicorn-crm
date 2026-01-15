using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Base
{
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

        /// <summary>
        /// Gets entities from a collection of ids
        /// </summary>
        /// <param name="dbSet">The Dbset in the database</param>
        /// <param name="ids">the list of Ids, can be null</param>
        /// <typeparam name="T">The entity type</typeparam>
        /// <returns>The entities corresponding to the ids, or null if ids is null</returns>
        /// <exception cref="KeyNotFoundException">If any of the entities is not found by the id</exception>
        protected async Task<List<T>> GetRelatedEntityByIdsAsync<T>(
            DbSet<T> dbSet,
            IEnumerable<Guid> ids
        )
            where T : BaseEntity
        {
            if (ids is null)
                return null;
            var idsArray = ids as Guid[] ?? ids.ToArray();

            var entities = await dbSet.Where(x => idsArray.Contains(x.Id)).ToListAsync();
            if (entities.Count != idsArray.Length)
                throw new KeyNotFoundException($"{nameof(T)} not found");

            return entities;
        }

        /// <summary>
        /// Gets entity with that id
        /// </summary>
        /// <param name="dbSet">The Dbset in the database</param>
        /// <param name="ids">the id/param>
        /// <typeparam name="T">The entity type</typeparam>
        /// <returns>The entity corresponding to the id, or null if id is empty</returns>
        /// <exception cref="KeyNotFoundException">If the entity is not found by the id</exception>
        protected async Task<T> GetRelatedEntityByIdAsync<T>(DbSet<T> dbSet, Guid id)
            where T : BaseEntity
        {
            if (id == Guid.Empty)
                return null;
            var entity = await dbSet.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                throw new KeyNotFoundException($"{nameof(T)} not found");

            return entity;
        }
    }
}
