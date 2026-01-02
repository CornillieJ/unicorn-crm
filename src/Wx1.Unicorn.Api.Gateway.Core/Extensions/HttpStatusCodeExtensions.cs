using System.Net;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Gateway.Core.Extensions;

public static class HttpStatusCodeExtensions
{
    public static ErrorType ToErrorType(this HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.NotFound => ErrorType.NotFound,
            HttpStatusCode.BadRequest => ErrorType.BadRequest,
            HttpStatusCode.Unauthorized => ErrorType.Unauthorized,
            HttpStatusCode.Forbidden => ErrorType.Forbidden,
            HttpStatusCode.TooManyRequests => ErrorType.TooManyRequests,
            HttpStatusCode.InternalServerError => ErrorType.Internal,
            HttpStatusCode.Conflict => ErrorType.Conflict,
            HttpStatusCode.UnprocessableEntity => ErrorType.Validation,
            HttpStatusCode.ServiceUnavailable => ErrorType.Database,
            HttpStatusCode.GatewayTimeout => ErrorType.Internal,
            HttpStatusCode.NotImplemented => ErrorType.Internal,
            HttpStatusCode.BadGateway => ErrorType.Internal,
            HttpStatusCode.RequestTimeout => ErrorType.Internal,
            HttpStatusCode.InsufficientStorage => ErrorType.Internal,
            HttpStatusCode.LoopDetected => ErrorType.Internal,
            _ => ErrorType.Unknown,
        };
    }
}
