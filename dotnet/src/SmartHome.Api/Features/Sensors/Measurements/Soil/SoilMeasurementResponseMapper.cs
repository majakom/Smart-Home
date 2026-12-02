using SmartHome.Api.Features.Sensors.Measurements.Soil;

namespace SmartHome.Api.Features.Sensors.Measurements.Shared;

public static class SoilMeasurementResponseMapper
{
    public static SoilMeasurementResponse Map(Domain.Measurements.SoilMeasurement measurement)
    {
        return new SoilMeasurementResponse(
            measurement.Id.Value,
            measurement.SourceMessageId.Value,
            measurement.SensorId.Value,
            measurement.MeasuredAtUtc,
            measurement.ReceivedAtUtc,
            measurement.TemperatureCelsius,
            measurement.MoisturePercent
        );
    }
}
