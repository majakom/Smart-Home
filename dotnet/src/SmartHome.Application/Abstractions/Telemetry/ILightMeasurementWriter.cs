using SmartHome.Domain.Measurements;

namespace SmartHome.Application.Abstractions.Telemetry;

public interface ILightMeasurementWriter
{
    Task<bool> TryAddAsync(
        LightMeasurement measurement,
        CancellationToken cancellationToken
    );
}
