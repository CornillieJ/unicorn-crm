using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Gateway.Core.Exceptions;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class ErrorHandlingService
    {
        public static async Task<ResultModel<T>> TryAsync<T>(Func<Task<T>> func)
        {
            try
            {
                var value = await func();
                if (value == null)
                    throw new KeyNotFoundException();
                return ResultModel<T>.Success(value);
            }
            catch (KeyNotFoundException keyException)
            {
                if (string.IsNullOrWhiteSpace(keyException.Message))
                    return ResultModel<T>.NotFound("No Result");

                return ResultModel<T>.NotFound(keyException.Message);
            }
            catch (ApiException apiException)
            {
                return ResultModel<T>.Failure(apiException.ErrorType, apiException.Message);
            }
            catch (Exception ex)
            {
                return ResultModel<T>.Failure(ErrorType.Unknown, ex.Message);
            }
        }
    }
}
