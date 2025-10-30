using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;
namespace Wx1.Unicorn.Api.Crm.Core.Services.Base;

public abstract class BaseService<T> where T: BaseEntity
{
    public DbSet<T> DbSet { get; set; }
    protected ApplicationDbContext DbContext { get; }

    public BaseService(ApplicationDbContext dbContext, DbSet<T> dbSet)
    {
        DbContext = dbContext;
        DbSet = dbSet;
    }

    public async Task<ResultModel<bool>> DeleteAsync(Guid id)
    {
        return await ServiceHelper.TryAsync<bool>(async () =>
        {
            var result = await SimpleGetByIdAsync(id);
            if (result.IsSuccess != true)
                throw new KeyNotFoundException("Invalid book Id");
            
            DbSet.Remove(result.Data);
            await DbContext.SaveChangesAsync();
            return true;
        });
    }
    
    public async Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id)
    {
        return await ServiceHelper.TryAsync(async () =>
            await DbSet.AnyAsync(e => e.Id == id));
    }

    private async Task<ResultModel<T>> SimpleGetByIdAsync(Guid id)
    {
        return await ServiceHelper.TryAsync<T>(async () => {
            return await DbSet.FirstOrDefaultAsync(x=>x.Id == id);
        });
    }
}