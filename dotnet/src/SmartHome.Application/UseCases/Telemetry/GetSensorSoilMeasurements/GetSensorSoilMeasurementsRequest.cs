using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorSoilMeasurements;

public sealed record GetSensorSoilMeasurementsRequest(
    SensorId SensorId,
    DateTime FromUtc,
    DateTime ToUtc,
    int Limit = 100
);
