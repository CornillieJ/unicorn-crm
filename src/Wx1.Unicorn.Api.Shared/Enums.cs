namespace Wx1.Unicorn.Api.Shared;

public enum ErrorType
{
    None,
    NotFound,
    Validation,
    Unauthorized,
    Forbidden,
    Conflict,
    Database,
    Unknown,
    Internal,
    BadRequest,
    TooManyRequests,
}
