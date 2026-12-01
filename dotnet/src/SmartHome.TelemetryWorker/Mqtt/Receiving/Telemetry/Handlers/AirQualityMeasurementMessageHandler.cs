using System.Text.Json;
using SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;
using SmartHome.TelemetryWorker.Mqtt.Contracts.Incoming.Telemetry;
using SmartHome.TelemetryWorker.Mqtt.Topics.Telemetry;

namespace SmartHome.TelemetryWorker.Mqtt.Receiving.Telemetry.Handlers;

public sealed class AirQualityMeasurementMessageHandler : ITelemetryMessageHandler
{
    private readonly RecordAirQualityMeasurementUseCase _useCase;
    private readonly TelemetryOutcomeLogger _outcomeLogger;
    private readonly ILogger<AirQualityMeasurementMessageHandler> _logger;

    public AirQualityMeasurementMessageHandler(
        RecordAirQualityMeasurementUseCase useCase,
        TelemetryOutcomeLogger outcomeLogger,
        ILogger<AirQualityMeasurementMessageHandler> logger
    )
    {
        _useCase = useCase;
        _outcomeLogger = outcomeLogger;
        _logger = logger;
    }

    public SensorCategory Category => SensorCategory.AirQuality;

    public async Task HandleAsync(
        TelemetryTopic topic,
        ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken
    )
    {
        AirQualityMeasurementMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<AirQualityMeasurementMessage>(payload.Span);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(
                exception,
                "Ignoring air-quality telemetry message with invalid JSON from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }

        if (message is null)
        {
            _logger.LogWarning(
                "Ignoring empty air-quality telemetry message from sensor {SensorId}.",
                topic.SensorId
            );
            return;
        }

        RecordAirQualityMeasurementRequest request = new(
            SourceMessageId: new SourceMessageId(message.SourceMessageId),
            SensorId: topic.SensorId,
            DeviceId: topic.DeviceId,
            MeasuredAtUtc: message.MeasuredAtUtc.UtcDateTime,
            Pm25MicrogramsPerCubicMeter: message.Pm25MicrogramsPerCubicMeter,
            Pm10MicrogramsPerCubicMeter: message.Pm10MicrogramsPerCubicMeter
        );

        RecordAirQualityMeasurementResult result = await _useCase.ExecuteAsync(request, cancellationToken);

        _outcomeLogger.Log(
            result.Outcome,
            result.RejectionReason,
            Category.ToString(),
            topic.SensorId.ToString()
        );
    }
}
