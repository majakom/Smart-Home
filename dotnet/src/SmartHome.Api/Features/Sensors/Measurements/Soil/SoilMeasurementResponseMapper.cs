using SmartHome.Domain.Measurements;

namespace SmartHome.Api.Features.Sensors.Measurements.Soil;

public static class SoilMeasurementResponseMapper
{
    public static SoilMeasurementResponse Map(SoilMeasurement measurement)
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
