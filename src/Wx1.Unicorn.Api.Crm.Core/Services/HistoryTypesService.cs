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
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services
{
    public class HistoryTypesService : BaseService<HistoryType>, IHistoryTypesService
    {
        private readonly ApplicationDbContext _dbContext;

        public HistoryTypesService(ApplicationDbContext dbContext)
            : base(dbContext, dbContext.HistoryTypes)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultModel<HistoryType>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            return null;
            //if (requestModel is not HistoryTypeCreateRequestModel createRequestModel)
            //    return ResultModel<HistoryType>.Failure(ErrorType.Forbidden, "Invalid request model");

            //return await ServiceHelper.TryAsync<HistoryType>(async () =>
            //{
            //    //get navigation props (will probably have to update the requestModel here)
            //    var histories = await _dbContext
            //        .Histories.Where(h => createRequestModel.HistoryTypeId.Contains(h.Id))
            //        .ToListAsync();

            //    //create the entity
            //    var historyType = new HistoryType()
            //    {
            //        Name = createRequestModel.Name,
            //        Description = createRequestModel.Description,
            //        CreatedAt = DateTime.UtcNow,
            //        UpdatedAt = DateTime.UtcNow,
            //        Histories = histories ?? []
            //    };

            //    //Create in db
            //    var entry = await _dbContext.HistoryTypes.AddAsync(historyType);
            //    await _dbContext.SaveChangesAsync();
            //    return entry.Entity;
            //});
        }

        public Task<ResultModel<HistoryType>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            throw new NotImplementedException();
        }
    }
}
