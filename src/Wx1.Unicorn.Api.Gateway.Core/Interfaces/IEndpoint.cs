using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Gateway.Core.Interfaces
{
    public interface IEndpoint<TModel>
    {
        public Task<IEnumerable<TModel>> GetAllAsync();
        public Task<TModel> GetByIdAsync(Guid id);
        public Task<TModel> PostAsync(TModel model);
        public Task<TModel> PostWithFileAsync(TModel model, Stream stream);
        public Task<TModel> PostWithoutErrorHandlingAsync(TModel model);
        public Task<TModel> PutAsync(TModel model);
        public Task<TModel> PutWithFileAsync(TModel model, Stream stream);
        public Task<bool> DeleteAsync(Guid id);
    }
}
