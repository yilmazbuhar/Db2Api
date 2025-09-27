using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tb.ExceptionHandling;

namespace db2api.API;

[Consumes("application/json")]
[Produces("application/json")]
[ProducesResponseType(400, Type = typeof(ValidationErrorResponse))]
[ProducesResponseType(404, Type = typeof(ApiErrorResponse))]
[ProducesResponseType(409, Type = typeof(ApiErrorResponse))]
[ProducesResponseType(422, Type = typeof(ApiErrorResponse))]
[ProducesResponseType(401, Type = typeof(ApiErrorResponse))]
[ApiController]
public abstract class MediatrController : ControllerBase
{
    private IMediator _mediator;
    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>();
}