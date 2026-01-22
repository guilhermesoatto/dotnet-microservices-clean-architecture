using MassTransit;
using MediatR;
using Telemetry.Application.Commands;
using Telemetry.Application.DTOs;
using Telemetry.Application.Messages;
using Telemetry.Domain.Entities;
using Telemetry.Domain.Repositories;
using Shared.Common.Application;

namespace Telemetry.Application.Handlers;

public class CreateTelemetryEventCommandHandler : IRequestHandler<CreateTelemetryEventCommand, Result<TelemetryEventDto>>
{
    private readonly ITelemetryEventRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateTelemetryEventCommandHandler(
        ITelemetryEventRepository repository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<TelemetryEventDto>> Handle(CreateTelemetryEventCommand request, CancellationToken cancellationToken)
    {
        var telemetryEvent = new TelemetryEvent(
            request.EventType,
            request.Source,
            request.Data,
            request.Metadata,
            request.UserId
        );

        await _repository.AddAsync(telemetryEvent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Publish message to RabbitMQ via MassTransit
        var message = new TelemetryEventMessage
        {
            Id = telemetryEvent.Id,
            EventType = telemetryEvent.EventType,
            Source = telemetryEvent.Source,
            Data = telemetryEvent.Data,
            Metadata = telemetryEvent.Metadata,
            Timestamp = telemetryEvent.Timestamp,
            UserId = telemetryEvent.UserId
        };

        await _publishEndpoint.Publish(message, cancellationToken);

        var dto = new TelemetryEventDto(
            telemetryEvent.Id,
            telemetryEvent.EventType,
            telemetryEvent.Source,
            telemetryEvent.Data,
            telemetryEvent.Metadata,
            telemetryEvent.Timestamp,
            telemetryEvent.UserId,
            telemetryEvent.CreatedAt
        );

        return Result.Success(dto);
    }
}
