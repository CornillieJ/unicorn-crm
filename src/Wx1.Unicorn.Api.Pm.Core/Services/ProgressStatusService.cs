using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services.Base;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Pm.Core.Services;

public class ProgressStatusService : BaseService<ProgressStatus>, IProgressStatusService
{
    public ProgressStatusService(ApplicationDbContext dbContext) : base(dbContext, dbContext.ProgressStatuses)
    {
    }
    
    public Task<ResultModel<ProgressStatus>> CreateNewAsync(ICreateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
    
    public Task<ResultModel<ProgressStatus>> UpdateAsync(IUpdateRequestModel requestModel)
    {
        throw new NotImplementedException();
    }
}
