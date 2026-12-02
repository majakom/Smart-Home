namespace SmartHome.Api.Features.Sensors.Measurements.Light;

public sealed record LightMeasurementResponse(
    Guid Id,
    long SourceMessageId,
    Guid SensorId,
    DateTime MeasuredAtUtc,
    DateTime ReceivedAtUtc,
    decimal? IlluminanceLux
);
