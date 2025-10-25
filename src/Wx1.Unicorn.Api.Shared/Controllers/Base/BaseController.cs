using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Wx1.Unicorn.Api.Shared.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public abstract class BaseController : Controller { }
