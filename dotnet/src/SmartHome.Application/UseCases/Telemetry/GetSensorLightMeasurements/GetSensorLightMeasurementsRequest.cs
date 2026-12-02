using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorLightMeasurements;

public sealed record GetSensorLightMeasurementsRequest(
    SensorId SensorId,
    DateTime FromUtc,
    DateTime ToUtc,
    int Limit = 100
);
