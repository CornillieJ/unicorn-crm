using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Base;

public class BaseServiceWithoutIncludes<T> : BaseService<T>
    where T : BaseEntity
{
    public BaseServiceWithoutIncludes(ApplicationDbContext dbContext, DbSet<T> dbSet)
        : base(dbContext, dbSet) { }

    public async Task<ResultModel<IEnumerable<T>>> GetAllAsync()
    {
        return await ServiceHelper.TryAsync<IEnumerable<T>>(async () => await DbSet.ToListAsync());
    }

    public async Task<ResultModel<T>> GetByIdAsync(Guid id)
    {
        return await ServiceHelper.TryAsync<T>(async () =>
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        });
    }

    public async Task<ResultModel<IEnumerable<T>>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        if (ids is null)
            return ResultModel<IEnumerable<T>>.Failure(ErrorType.Validation, "Invalid ids");

        return await ServiceHelper.TryAsync<IEnumerable<T>>(async () =>
            await DbSet.Where(t => ids.Contains(t.Id)).ToListAsync()
        );
    }
}
