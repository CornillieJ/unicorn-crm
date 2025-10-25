namespace Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

public class ResultModel<T>
{
    public T Data { get; set; }
    public IEnumerable<string> Errors { get; set; }
    public bool IsSuccess => Data is not null && !Errors.Any();
    public ErrorType ErrorType { get; set; }

    internal ResultModel(
        T data,
        ErrorType errorType = ErrorType.None,
        IEnumerable<string> errors = null
    )
    {
        Data = data;
        ErrorType = errorType;
        Errors = errors ?? [];
    }

    internal ResultModel(T data, ErrorType errorType, string error)
    {
        Data = data;
        ErrorType = errorType;
        Errors = [error];
    }

    public static ResultModel<T> Copy<TSource>(ResultModel<TSource> source)
    {
        if (source.Data is T dataAsT)
            return new ResultModel<T>(dataAsT, source.ErrorType, source.Errors);
        return Failure(source.ErrorType, source.Errors);
    }

    internal static ResultModel<T> Success(T data) => new(data);

    internal static ResultModel<T> Failure(
        ErrorType errorType,
        IEnumerable<string> errors = null
    ) => new(default, errorType, errors);

    internal static ResultModel<T> Failure(ErrorType errorType, string error = null) =>
        new(default, errorType, error);

    internal static ResultModel<T> NotFound(IEnumerable<string> errors = null) =>
        new(default, ErrorType.NotFound, errors);

    internal static ResultModel<T> NotFound(string error = null) =>
        new(default, ErrorType.NotFound, error);

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<IEnumerable<string>, TResult> onError,
        Func<IEnumerable<string>, TResult> onNotFound = null,
        Func<IEnumerable<string>, TResult> onUnauthorized = null,
        Func<IEnumerable<string>, TResult> onValidationProblem = null,
        Func<IEnumerable<string>, TResult> onForbidden = null,
        Func<IEnumerable<string>, TResult> onConflict = null
    )
    {
        if (IsSuccess)
            return onSuccess(Data);
        return ErrorType switch
        {
            ErrorType.Validation => onValidationProblem is not null
                ? onValidationProblem(Errors)
                : onError(Errors),
            ErrorType.NotFound => onNotFound is not null ? onNotFound(Errors) : onError(Errors),
            ErrorType.Unauthorized => onUnauthorized is not null
                ? onUnauthorized(Errors)
                : onError(Errors),
            ErrorType.Forbidden => onForbidden is not null ? onForbidden(Errors) : onError(Errors),
            ErrorType.Conflict => onConflict is not null ? onConflict(Errors) : onError(Errors),
            ErrorType.Unknown => onError(Errors),
            _ => onError(Errors),
        };
    }
}
