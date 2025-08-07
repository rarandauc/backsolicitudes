using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Common.Models;

namespace webApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;

    protected BaseApiController() { }

    protected BaseApiController(ISender mediator)
    {
        _mediator = mediator;
    }

    public ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
       

    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return BadRequest(new { errors = result.Errors });
    }

    protected ActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return Ok();

        return BadRequest(new { errors = result.Errors });
    }

    protected ActionResult<PaginatedResult<T>> HandlePaginatedResult<T>(Result<PaginatedResult<T>> result)
    {
        if (result.IsSuccess)
        {
            var paginatedResult = result.Value!;
            Response.Headers.Append("X-Total-Count", paginatedResult.TotalCount.ToString());
            Response.Headers.Append("X-Total-Pages", paginatedResult.TotalPages.ToString());
            Response.Headers.Append("X-Current-Page", paginatedResult.PageNumber.ToString());
            Response.Headers.Append("X-Page-Size", paginatedResult.PageSize.ToString());

            return Ok(paginatedResult);
        }

        return BadRequest(new { errors = result.Errors });
    }
}
