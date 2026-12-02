using SmartHome.Domain.Measurements;

namespace SmartHome.Api.Features.Sensors.Measurements.Light;

public static class LightMeasurementResponseMapper
{
    public static LightMeasurementResponse Map(LightMeasurement measurement)
    {
        return new LightMeasurementResponse(
            measurement.Id.Value,
            measurement.SourceMessageId.Value,
            measurement.SensorId.Value,
            measurement.MeasuredAtUtc,
            measurement.ReceivedAtUtc,
            measurement.IlluminanceLux
        );
    }
}
