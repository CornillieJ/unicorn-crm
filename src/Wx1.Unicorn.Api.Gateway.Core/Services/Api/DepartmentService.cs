using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Helpers;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Api
{
    public class DepartmentService : IDepartmentService
    {
        const string BaseUrl = "api/crm/people";
        const string MeetingUrl = "api/pm/people";
        private readonly IApiService _apiService;

        public DepartmentService()
        {
            _apiService = new ApiService(new HttpClient(), new TokenService());
        }

        public async Task<ResultModel<IEnumerable<Department>>> GetAllAsync()
        {
            return await _apiService.GetAsync<IEnumerable<Department>>(BaseUrl + "/departments");
        }

        public async Task<ResultModel<Department>> GetByIdAsync(Guid id)
        {
            return await _apiService.GetAsync<Department>(BaseUrl + "/departments", id);
        }

        public async Task<ResultModel<IEnumerable<Department>>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            var apiResult = await _apiService.GetAsync<IEnumerable<Department>>(BaseUrl + "/departments/batch");
            return await ServiceHelper.TryAsync<IEnumerable<Department>>(async () => apiResult.Data.Where(d => ids.Contains(d.Id)));
        }

        public async Task<ResultModel<Department>> CreateNewAsync(ICreateRequestModel requestModel)
        {
            return await _apiService.PostAsync<Department>(BaseUrl + "/departments", requestModel);
        }

        public async Task<ResultModel<Department>> UpdateAsync(IUpdateRequestModel requestModel)
        {
            return await _apiService.PutAsync<Department>(BaseUrl + "/departments", requestModel);
        }

        public async Task<ResultModel<bool>> DeleteAsync(Guid id)
        {
            return await _apiService.DeleteAsync(BaseUrl + "/departments", id);
        }
    }
}
