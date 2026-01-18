using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Helpers;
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
            return await ServiceHelper.TryAsync<IEnumerable<Logistic>>(async () =>
            {
                return await _dbContext.Logistics
                    .Include(l => l.Attendees)
                    .Include(l => l.StartLocation)
                    .Include(l => l.EndLocation)
                    .Include(l => l.Type)
                    .Include(l => l.ProgressStatus)
                    .Where(l => l.ServiceId == serviceId)
                    .ToListAsync();
            });
        }
    }
}
