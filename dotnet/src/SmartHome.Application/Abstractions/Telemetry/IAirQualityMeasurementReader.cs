using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface IAirQualityMeasurementReader
{
    Task<IReadOnlyList<AirQualityMeasurement>> GetBySensorIdAsync(
        SensorId sensorId,
        DateTime fromUtc,
        DateTime toUtc,
        int limit,
        CancellationToken cancellationToken
    );
}
