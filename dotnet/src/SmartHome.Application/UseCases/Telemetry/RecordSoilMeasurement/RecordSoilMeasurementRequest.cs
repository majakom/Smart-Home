using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;

public sealed record RecordSoilMeasurementRequest(
    SourceMessageId SourceMessageId,
    SensorId SensorId,
    DeviceId DeviceId,
    DateTime MeasuredAtUtc,
    decimal? TemperatureCelsius,
    decimal? MoisturePercent
);
