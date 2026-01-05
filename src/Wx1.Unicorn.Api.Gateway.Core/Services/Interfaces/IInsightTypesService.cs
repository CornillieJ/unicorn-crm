using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IInsightTypesService
    {
        public Task<ResultModel<T>> GetInsightsOfTypeAsync<T>(string url, object id);
    }
}
