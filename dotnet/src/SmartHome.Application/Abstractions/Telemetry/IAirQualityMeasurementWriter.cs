using SmartHome.Domain.Measurements;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface IAirQualityMeasurementWriter
{
    Task<bool> TryAddAsync(
        AirQualityMeasurement measurement,
        CancellationToken cancellationToken
    );
}
