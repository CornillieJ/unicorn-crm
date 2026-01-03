using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class ErrorHandlingService
    {

        public async Task<T?> TryExecuteAsync<T>(Func<Task<T?>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return default;
            }
        }

        public async Task TryExecuteAsync(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }

        private void HandleException(Exception exception)
        {
            var errorMessage = exception.Message;
            //TODO: Write custom logic to catch API errors, log them, show notifications, etc.
            // This is different from my ServiceHelper since this is focused on API error handling
            // The serviceHelper wraps the result in a ResultModel, this does not.
        }
    }
}
