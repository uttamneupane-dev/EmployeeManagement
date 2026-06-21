using EmployeeManagement.Application.Shared;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult ToActionResult(ApiResult result) => result.Status switch
    {
        ResultStatus.Ok => Ok(result),
        ResultStatus.Created => StatusCode(StatusCodes.Status201Created, result),
        ResultStatus.NoContent => NoContent(),
        ResultStatus.NotFound => NotFound(result),
        ResultStatus.Conflict => Conflict(result),
        ResultStatus.BadRequest => BadRequest(result),
        ResultStatus.Unauthorized => Unauthorized(result),
        ResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
        ResultStatus.UnprocessableEntity => UnprocessableEntity(result),
        _ => StatusCode(StatusCodes.Status500InternalServerError, result)
    };
}
