using System.Data.Common;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Shared.Helpers;

public class ServiceHelper
{
    /// <summary>
    /// Executes an async function and wraps the result in a ResultModel of type T
    /// This is created to minimize repetitive error catching on all possible issues that can come up
    /// </summary>
    /// <param name="func">
    /// The async Func to execute. Should return a value of type <typeparamref name="T"/>.
    /// </param>
    /// <typeparam name="T">
    /// The type of the result returned by the asynchronous function.
    /// </typeparam>
    /// <returns>
    /// A Task With a ResultModel containing the result of the Func
    /// </returns>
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
            
            return  ResultModel<T>.NotFound(keyException.Message);
        }
        catch (DbException dbException)
        {
            return ResultModel<T>.Failure(ErrorType.Database, dbException.Message);
        }
        catch (Exception ex)
        {
            return ResultModel<T>.Failure(ErrorType.Unknown, ex.Message);
        }
    }
}
