using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class ApiEndpoint<TModel, TDto> : IEndpoint<TModel>
    {
        protected IApiService ApiService { get; }
        public string EndpointUrl { get; }
        public Func<TDto, TModel> ToModel { get; set; }
        public Func<TModel, TDto> ToDto { get; set; }

        public ApiEndpoint(IApiService apiService, string endpointUrl)
        {
            ApiService = apiService;
            EndpointUrl = endpointUrl;
        }
        public async Task<IEnumerable<TModel>> GetAllAsync()
        {
            var result = await ApiService.GetAsync<IEnumerable<TDto>>(EndpointUrl);
            return result?.Select(ToModel) ?? [];
        }

        public async Task<TModel> GetByIdAsync(Guid id)
        {
            var result = await ApiService.GetAsync<TDto>(EndpointUrl, id);
            return ToModel(result);
        }

        public async Task<TModel> PostAsync(TModel model)
        {
            var result = await ApiService.PostAsync<TDto>(EndpointUrl, ToDto(model));
            return ToModel(result);
        }
        public async Task<TModel> PostWithFileAsync(TModel model, Stream stream)
        {
            var result = await ApiService.PostWithFileAsync<model>(EndpointUrl, ToDto(model), stream);
            return ToModel(result);
        }
        public async Task<TModel> PostWithoutErrorHandlingAsync(TModel model)
        {
            var result = await ApiService.PostWithoutErrorHandlingAsync<TDto>(EndpointUrl, ToDto(model));
            return ToModel(result);
        }

        public async Task<TModel> PutAsync(TModel model)
        {
            var result = await ApiService.PutAsync<TDto>(EndpointUrl, ToDto(model));
            return ToModel(result);
        }
        public async Task<TModel> PutWithFileAsync(TModel model, Stream stream)
        {
            var result = await ApiService.PutWithFileAsync<model>(EndpointUrl, ToDto(model), stream);
            return ToModel(result);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            await ApiService.DeleteAsync(EndpointUrl, id.ToString());
            return true;
        }

    }
}
