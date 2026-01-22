using MassTransit;
using Microsoft.Extensions.Logging;
using Analysis.Application.Messages;
using Analysis.Application.Services;
using Analysis.Domain.Entities;
using Analysis.Domain.Repositories;
using Shared.Common.Application;

namespace Analysis.Application.Consumers;

public class TelemetryEventConsumer : IConsumer<TelemetryEventMessage>
{
    private readonly IAnalysisResultRepository _repository;
    private readonly IAnalysisService _analysisService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TelemetryEventConsumer> _logger;

    public TelemetryEventConsumer(
        IAnalysisResultRepository repository,
        IAnalysisService analysisService,
        IUnitOfWork unitOfWork,
        ILogger<TelemetryEventConsumer> logger)
    {
        _repository = repository;
        _analysisService = analysisService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TelemetryEventMessage> context)
    {
        var message = context.Message;
        
        _logger.LogInformation(
            "Processing telemetry event {EventId} of type {EventType} from {Source}",
            message.Id,
            message.EventType,
            message.Source);

        var analysisResult = new AnalysisResult(
            message.Id,
            message.EventType,
            "AutomatedAnalysis"
        );

        try
        {
            analysisResult.MarkAsProcessing();
            await _repository.AddAsync(analysisResult, context.CancellationToken);
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            // Perform analysis
            var (result, metrics) = await _analysisService.AnalyzeAsync(
                message.EventType,
                message.Data,
                message.Metadata,
                context.CancellationToken);

            analysisResult.Complete(result, metrics);
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            _logger.LogInformation(
                "Successfully analyzed telemetry event {EventId}. Result: {Result}",
                message.Id,
                result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to analyze telemetry event {EventId}",
                message.Id);

            analysisResult.Fail(ex.Message);
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);
        }
    }
}
