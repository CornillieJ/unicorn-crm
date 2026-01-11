using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IRequestStatusesService
    {
        public Task<ResultModel<T>> GetEventsByRequestStatusAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetProjectsByRequestStatusAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetMeetingsByRequestStatusAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetSessionsByRequestStatusAsync<T>(string url, object id);
    }
}
