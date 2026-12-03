using BasicHexagonal.Application.Examples;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BasicHexagonal.Api.Controllers;

[ApiController]
[Route("api/examples")]
public sealed class ExamplesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ExampleDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExampleDto>> Create(
        CreateExample command,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await sender.Send(command, cancellationToken);
            return Created("api/examples", result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid example",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ExampleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExampleDto>>> List(
        CancellationToken cancellationToken) =>
        Ok(await sender.Send(new ListExamples(), cancellationToken));
}