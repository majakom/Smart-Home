namespace SmartHome.Api.Features.Sensors.Measurements.Soil;

public sealed record SoilMeasurementResponse(
    Guid Id,
    long SourceMessageId,
    Guid SensorId,
    DateTime MeasuredAtUtc,
    DateTime ReceivedAtUtc,
    decimal? TemperatureCelsius,
    decimal? MoisturePercent
);
