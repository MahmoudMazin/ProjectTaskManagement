using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.Application.Common.Models;

namespace ProjectTaskManagement.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult ToActionResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.FromResult(result));
        }

        return ResolveErrorResult(result.Errors, () => ApiResponse.Fail(result.Errors));
    }

    protected IActionResult ToActionResult<T>(Result<T> result, Func<T, IActionResult>? onSuccess = null)
    {
        if (result.IsSuccess)
        {
            return onSuccess is not null
                ? onSuccess(result.Value!)
                : Ok(ApiResponse<T>.FromResult(result));
        }

        return ResolveErrorResult(result.Errors, () => ApiResponse<T>.Fail(result.Errors));
    }

    private IActionResult ResolveErrorResult(string[] errors, Func<object> responseFactory)
    {
        if (errors.Any(e => e.Contains("not found", StringComparison.OrdinalIgnoreCase)))
        {
            return NotFound(responseFactory());
        }

        if (errors.Any(e => e.Contains("not authenticated", StringComparison.OrdinalIgnoreCase)))
        {
            return Unauthorized(responseFactory());
        }

        if (errors.Any(e => e.Contains("already registered", StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(responseFactory());
        }

        return BadRequest(responseFactory());
    }
}
