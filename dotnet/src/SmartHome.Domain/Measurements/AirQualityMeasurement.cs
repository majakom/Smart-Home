using SmartHome.Domain.Sensors;

namespace SmartHome.Domain.Measurements;

public sealed class AirQualityMeasurement
{
    public AirQualityMeasurementId Id { get; private set; }
    public SourceMessageId SourceMessageId { get; private set; }
    public SensorId SensorId { get; private set; }
    public DateTime MeasuredAtUtc { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; }
    public decimal? Pm25MicrogramsPerCubicMeter { get; private set; }
    public decimal? Pm10MicrogramsPerCubicMeter { get; private set; }

    private AirQualityMeasurement() { }

    public AirQualityMeasurement(
        SourceMessageId sourceMessageId,
        SensorId sensorId,
        DateTime measuredAtUtc,
        DateTime receivedAtUtc,
        decimal? pm25MicrogramsPerCubicMeter = null,
        decimal? pm10MicrogramsPerCubicMeter = null)
    {
        if (sourceMessageId.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(sourceMessageId), "Source message ID must be a positive sensor sequence number.");

        if (sensorId.IsEmpty)
            throw new ArgumentException("Sensor ID cannot be empty.", nameof(sensorId));

        if (measuredAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Measurement timestamp must be in UTC.", nameof(measuredAtUtc));

        if (receivedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Received timestamp must be in UTC.", nameof(receivedAtUtc));

        if (pm25MicrogramsPerCubicMeter is < 0m or > 999.9m)
            throw new ArgumentOutOfRangeException(nameof(pm25MicrogramsPerCubicMeter), "PM2.5 concentration must be between 0.0 and 999.9 µg/m³.");

        if (pm10MicrogramsPerCubicMeter is < 0m or > 999.9m)
            throw new ArgumentOutOfRangeException(nameof(pm10MicrogramsPerCubicMeter), "PM10 concentration must be between 0.0 and 999.9 µg/m³.");

        Id = AirQualityMeasurementId.New();
        SourceMessageId = sourceMessageId;
        SensorId = sensorId;
        MeasuredAtUtc = measuredAtUtc;
        ReceivedAtUtc = receivedAtUtc;
        Pm25MicrogramsPerCubicMeter = pm25MicrogramsPerCubicMeter;
        Pm10MicrogramsPerCubicMeter = pm10MicrogramsPerCubicMeter;
    }
}
