using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;

public sealed record RecordLightMeasurementRequest(
    SourceMessageId SourceMessageId,
    SensorId SensorId,
    DeviceId DeviceId,
    DateTime MeasuredAtUtc,
    decimal? IlluminanceLux
);
