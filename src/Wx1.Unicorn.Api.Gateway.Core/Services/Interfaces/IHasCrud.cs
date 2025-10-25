using Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Gateway.Core.Services.Models.ResultModels;
namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;

public interface IHasCrud<TEntity>
{
    Task<ResultModel<IEnumerable<TEntity>>> GetAllAsync();
    Task<ResultModel<TEntity>> GetByIdAsync(Guid id);
    
    Task<ResultModel<TEntity>> CreateNewAsync(ICreateRequestModel requestModel);
    
    Task<ResultModel<TEntity>> UpdateAsync(IUpdateRequestModel requestModel);
    
    Task<ResultModel<bool>> DeleteAsync(Guid id);
    
    Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id);
}