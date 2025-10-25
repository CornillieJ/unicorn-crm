using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Shared.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this ResultModel<T> result,
        Controller controller,
        Func<T, IActionResult> func
    )
    {
        if (result is null)
            return controller.NotFound();

        return result.Match<IActionResult>(
            onSuccess: func,
            onError: controller.BadRequest,
            onConflict: controller.Conflict,
            onNotFound: _ => controller.NotFound(),
            onUnauthorized: _ => controller.Unauthorized(),
            onForbidden: _ => controller.Forbid(),
            onValidationProblem: errors =>
                controller.ValidationProblem(
                    new ValidationProblemDetails()
                    {
                        Errors = errors.ToDictionary(e => "Validation", e => new[] { e }),
                    }
                )
        );
    }
}
