using SmartHome.Domain.Measurements;

namespace SmartHome.Api.Features.Sensors.Measurements.AirQuality;

public static class AirQualityMeasurementResponseMapper
{
    public static AirQualityMeasurementResponse Map(AirQualityMeasurement measurement)
    {
        return new AirQualityMeasurementResponse(
            measurement.Id.Value,
            measurement.SourceMessageId.Value,
            measurement.SensorId.Value,
            measurement.MeasuredAtUtc,
            measurement.ReceivedAtUtc,
            measurement.Pm25MicrogramsPerCubicMeter,
            measurement.Pm10MicrogramsPerCubicMeter
        );
    }
}
