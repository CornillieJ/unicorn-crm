using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface ITopicsService
    {
        public Task<ResultModel<T>> GetMeetingsWithinTopicAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetProjectsWithinTopicAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetSessionsWithinTopicAsync<T>(string url, object id);
    }
}
