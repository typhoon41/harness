using GMForce.AI.Harness.Api.Models;
using GMForce.AI.Harness.Domain.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace GMForce.AI.Harness.Api.Controllers;

[ApiController]
[Route("api/runs")]
public class RunsController(IRunObserver observer, IRunControl control) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<OverviewResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Observe(CancellationToken cancellationToken) =>
        Ok(OverviewResponse.From(await observer.Observe(cancellationToken)));

    [HttpPost("{id:guid}/retry")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken) =>
        await control.Retry(id, cancellationToken) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        await control.Cancel(id, cancellationToken) ? NoContent() : NotFound();
}
