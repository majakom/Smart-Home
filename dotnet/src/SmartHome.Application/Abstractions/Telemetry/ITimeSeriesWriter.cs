using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface ITimeSeriesWriter
{
    Task WriteClimateAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? relativeHumidityPercent,
        CancellationToken cancellationToken
    );

    Task WriteLightAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? illuminanceLux,
        CancellationToken cancellationToken
    );

    Task WriteSoilAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? moisturePercent,
        CancellationToken cancellationToken
    );

    Task WriteAirQualityAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? pm25MicrogramsPerCubicMeter,
        decimal? pm10MicrogramsPerCubicMeter,
        CancellationToken cancellationToken
    );
}
