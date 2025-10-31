using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Shared.Services.Interfaces;

public interface IHasCrud<TEntity>
{
    Task<ResultModel<IEnumerable<TEntity>>> GetAllAsync();
    Task<ResultModel<TEntity>> GetByIdAsync(Guid id);
    Task<ResultModel<IEnumerable<TEntity>>> GetByIdsAsync(IEnumerable<Guid> id);

    Task<ResultModel<TEntity>> CreateNewAsync(ICreateRequestModel requestModel);

    Task<ResultModel<TEntity>> UpdateAsync(IUpdateRequestModel requestModel);

    Task<ResultModel<bool>> DeleteAsync(Guid id);

    Task<ResultModel<bool>> DoesEntityExistAsync(Guid? id);
}
