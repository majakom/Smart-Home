using SmartHome.Domain.Devices;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;

public sealed record RecordAirQualityMeasurementRequest(
    SourceMessageId SourceMessageId,
    SensorId SensorId,
    DeviceId DeviceId,
    DateTime MeasuredAtUtc,
    decimal? Pm25MicrogramsPerCubicMeter,
    decimal? Pm10MicrogramsPerCubicMeter
);
