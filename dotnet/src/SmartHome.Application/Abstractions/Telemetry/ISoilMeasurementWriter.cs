using SmartHome.Domain.Measurements;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface ISoilMeasurementWriter
{
    Task<bool> TryAddAsync(
        SoilMeasurement measurement,
        CancellationToken cancellationToken
    );
}
