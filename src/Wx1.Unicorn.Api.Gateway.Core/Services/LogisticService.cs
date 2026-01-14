using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class LogisticService : ILogisticService
    {
        private readonly ApplicationDbContext _dbContext;

        public LogisticService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResultModel<IEnumerable<Logistic>>> GetLogisticsForService(Guid serviceId)
        {
            var result = await _dbContext.Logistics.Where(l => l.ServiceId == serviceId).ToListAsync();
        }
    }
}
