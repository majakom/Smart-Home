using System.Text.Json;
using SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;
using SmartHome.TelemetryWorker.Mqtt.Contracts.Incoming.Telemetry;
using SmartHome.TelemetryWorker.Mqtt.Topics.Telemetry;

namespace SmartHome.TelemetryWorker.Mqtt.Receiving.Telemetry.Handlers;

public sealed class SoilMeasurementMessageHandler : ITelemetryMessageHandler
{
    private readonly RecordSoilMeasurementUseCase _useCase;
    private readonly TelemetryOutcomeLogger _outcomeLogger;
    private readonly ILogger<SoilMeasurementMessageHandler> _logger;

    public SoilMeasurementMessageHandler(
        RecordSoilMeasurementUseCase useCase,
        TelemetryOutcomeLogger outcomeLogger,
        ILogger<SoilMeasurementMessageHandler> logger
    )
    {
        _useCase = useCase;
        _outcomeLogger = outcomeLogger;
        _logger = logger;
    }

    public SensorCategory Category => SensorCategory.Soil;

    public async Task HandleAsync(
        TelemetryTopic topic,
        ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken
    )
    {
        SoilMeasurementMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<SoilMeasurementMessage>(payload.Span);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(
                exception,
                "Ignoring soil telemetry message with invalid JSON from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }
         
        if (message is null)
        {
            _logger.LogWarning(
                "Ignoring empty soil telemetry message from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }

        RecordSoilMeasurementRequest request = new(
            SourceMessageId: new SourceMessageId(message.SourceMessageId),
            SensorId: topic.SensorId,
            DeviceId: topic.DeviceId,
            MeasuredAtUtc: message.MeasuredAtUtc.UtcDateTime,
            TemperatureCelsius: message.TemperatureCelsius,
            MoisturePercent: message.MoisturePercent
        );

        RecordSoilMeasurementResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        _outcomeLogger.Log(
            result.Outcome,
            result.RejectionReason,
            Category.ToString(),
            topic.SensorId.ToString()
        );
    }
}
