using System.Text.Json;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Results;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;
using SmartHome.TelemetryWorker.Mqtt.Contracts.Incoming.Telemetry;
using SmartHome.TelemetryWorker.Mqtt.Topics.Telemetry;

namespace SmartHome.TelemetryWorker.Mqtt.Receiving.Telemetry.Handlers;

public sealed class LightMeasurementMessageHandler : ITelemetryMessageHandler
{
    private readonly RecordLightMeasurementUseCase _useCase;
    private readonly ITimeSeriesWriter _timeSeriesWriter;
    private readonly TelemetryOutcomeLogger _outcomeLogger;
    private readonly ILogger<LightMeasurementMessageHandler> _logger;

    public LightMeasurementMessageHandler(
        RecordLightMeasurementUseCase useCase,
        ITimeSeriesWriter timeSeriesWriter,
        TelemetryOutcomeLogger outcomeLogger,
        ILogger<LightMeasurementMessageHandler> logger
    )
    {
        _useCase = useCase;
        _timeSeriesWriter = timeSeriesWriter;
        _outcomeLogger = outcomeLogger;
        _logger = logger;
    }

    public SensorCategory Category => SensorCategory.Light;

    public async Task HandleAsync(
        TelemetryTopic topic,
        ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken
    )
    {
        LightMeasurementMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<LightMeasurementMessage>(payload.Span);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(
                exception,
                "Ignoring light telemetry message with invalid JSON from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }

        if (message is null)
        {
            _logger.LogWarning(
                "Ignoring empty light telemetry message from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }

        RecordLightMeasurementRequest request = new(
            SourceMessageId: new SourceMessageId(message.SourceMessageId),
            SensorId: topic.SensorId,
            DeviceId: topic.DeviceId,
            MeasuredAtUtc: message.MeasuredAtUtc.UtcDateTime,
            IlluminanceLux: message.IlluminanceLux
        );

        RecordLightMeasurementResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        if (result.Outcome == TelemetryOutcome.Recorded)
        {
            try
            {
                await _timeSeriesWriter.WriteLightAsync(
                    request.SensorId,
                    request.SourceMessageId,
                    request.MeasuredAtUtc,
                    request.IlluminanceLux,
                    cancellationToken
                );
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to write light measurement for sensor {SensorId} to InfluxDB; the PostgreSQL record remains saved.",
                    topic.SensorId
                );
            }
        }

        _outcomeLogger.Log(
            result.Outcome,
            result.RejectionReason,
            Category.ToString(),
            topic.SensorId.ToString()
        );
    }
}
