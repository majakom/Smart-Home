using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface ILightMeasurementReader
{
    Task<IReadOnlyList<LightMeasurement>> GetBySensorIdAsync(
        SensorId sensorId,
        DateTime fromUtc,
        DateTime toUtc,
        int limit,
        CancellationToken cancellationToken
    );
}
