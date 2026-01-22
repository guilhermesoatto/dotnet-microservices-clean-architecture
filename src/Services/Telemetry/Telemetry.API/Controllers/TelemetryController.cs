using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Telemetry.Application.Commands;
using Telemetry.Application.DTOs;

namespace Telemetry.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryController : ControllerBase
{
    private readonly IMediator _mediator;

    public TelemetryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("events")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateEvent([FromBody] CreateTelemetryEventDto dto)
    {
        var command = new CreateTelemetryEventCommand(
            dto.EventType,
            dto.Source,
            dto.Data,
            dto.Metadata,
            dto.UserId
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(CreateEvent), new { id = result.Value.Id }, result.Value);
    }
}
