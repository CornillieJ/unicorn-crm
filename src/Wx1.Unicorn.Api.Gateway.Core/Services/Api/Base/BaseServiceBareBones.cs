using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api.Base
{
    public class BaseServiceBareBones<T>
        where T : BaseEntity
    {
        public DbSet<T> DbSet { get; set; }
        protected ApplicationDbContext DbContext { get; }

        public BaseServiceBareBones(ApplicationDbContext dbContext, DbSet<T> dbSet)
        {
            DbContext = dbContext;
            DbSet = dbSet;
        }

        public async Task<ResultModel<bool>> DeleteAsync(Guid id)
        {
            return await ServiceHelper.TryAsync<bool>(async () =>
            {
                var result = await DbSet.FirstOrDefaultAsync(x => x.Id == id);
                if (result is null)
                    throw new KeyNotFoundException("Invalid Id");

                DbSet.Remove(result);
                await DbContext.SaveChangesAsync();
                return true;
            });
        }

        public async Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id)
        {
            return await ServiceHelper.TryAsync(async () => await DbSet.AnyAsync(e => e.Id == id));
        }
    }
}
