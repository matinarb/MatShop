using Microsoft.AspNetCore.Mvc;
using MatShop.Application.Utilities;

namespace Endpiont.api.Common;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected ActionResult ToActionResult(OperationResult result)
    {
        return result.Status switch
        {
            OperationResultStatus.Success => Ok(result),
            OperationResultStatus.NotFound => NotFound(result),
            OperationResultStatus.BadRequest => BadRequest(result),
            OperationResultStatus.Unauthorized => Unauthorized(result),
            OperationResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
            OperationResultStatus.Error => StatusCode(StatusCodes.Status500InternalServerError, result),
            _ => BadRequest(result)
        };
    }

    protected ActionResult ToActionResult<T>(OperationResult<T> result)
    {
        return result.Status switch
        {
            OperationResultStatus.Success => Ok(result),
            OperationResultStatus.NotFound => NotFound(result),
            OperationResultStatus.BadRequest => BadRequest(result),
            OperationResultStatus.Unauthorized => Unauthorized(result),
            OperationResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
            OperationResultStatus.Error => StatusCode(StatusCodes.Status500InternalServerError, result),
            _ => BadRequest(result)
        };
    }

    protected ActionResult ToCreatedActionResult<T>(
        OperationResult<T> result,
        string actionName,
        object? routeValues = null)
    {
        return result.Status switch
        {
            OperationResultStatus.Success => CreatedAtAction(actionName, routeValues, result),
            OperationResultStatus.NotFound => NotFound(result),
            OperationResultStatus.BadRequest => BadRequest(result),
            OperationResultStatus.Unauthorized => Unauthorized(result),
            OperationResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
            OperationResultStatus.Error => StatusCode(StatusCodes.Status500InternalServerError, result),
            _ => BadRequest(result)
        };
    }
}
