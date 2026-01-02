using System.Net;
using Wx1.Unicorn.Api.Shared;
namespace Wx1.Unicorn.Api.Gateway.Core.Exceptions;

public class ApiException : Exception
{
    public ErrorType ErrorType { get; }

    public ApiException(string message, ErrorType errorType) 
        : base(message) => ErrorType = errorType;
    
    
}