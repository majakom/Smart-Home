using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.GetSensorAirQualityMeasurements;

public sealed record GetSensorAirQualityMeasurementsRequest(
    SensorId SensorId,
    DateTime FromUtc,
    DateTime ToUtc,
    int Limit = 100
);
