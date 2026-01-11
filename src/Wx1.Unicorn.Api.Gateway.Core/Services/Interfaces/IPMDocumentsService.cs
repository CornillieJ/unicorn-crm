using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface IPMDocumentsService
    {
        public Task<ResultModel<T>> DownloadDocumentAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetDocumentsByTypesAsync<T>(string url, object ids);
        public Task<ResultModel<T>> GetMeetingRelatedToDocumentAsync<T>(string url, object id);
        public Task<ResultModel<T>> GetProjectRelatedToDocumentAsync<T>(string url, object id);
    }
}
