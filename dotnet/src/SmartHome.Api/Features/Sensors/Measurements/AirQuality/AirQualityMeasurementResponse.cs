namespace SmartHome.Api.Features.Sensors.Measurements.AirQuality;

public sealed record AirQualityMeasurementResponse(
    Guid Id,
    long SourceMessageId,
    Guid SensorId,
    DateTime MeasuredAtUtc,
    DateTime ReceivedAtUtc,
    decimal? Pm25MicrogramsPerCubicMeter,
    decimal? Pm10MicrogramsPerCubicMeter
);
