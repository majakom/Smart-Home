using SmartHome.Domain.Sensors;

namespace SmartHome.Domain.Measurements;

public sealed class LightMeasurement
{
    public LightMeasurementId Id { get; private set; }
    public SourceMessageId SourceMessageId { get; private set; }
    public SensorId SensorId { get; private set; }
    public DateTime MeasuredAtUtc { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; }
    public decimal? IlluminanceLux { get; private set; }

    private LightMeasurement() { }

    public LightMeasurement(
        SourceMessageId sourceMessageId,
        SensorId sensorId,
        DateTime measuredAtUtc,
        DateTime receivedAtUtc,
        decimal? illuminanceLux = null)
    {
        if (sourceMessageId.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(sourceMessageId), "Source message ID must be a positive sensor sequence number.");

        if (sensorId.IsEmpty)
            throw new ArgumentException("Sensor ID cannot be empty.", nameof(sensorId));

        if (measuredAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Measurement timestamp must be in UTC.", nameof(measuredAtUtc));

        if (receivedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Received timestamp must be in UTC.", nameof(receivedAtUtc));

        if (illuminanceLux is < 0m or > 120_000m)
            throw new ArgumentOutOfRangeException(nameof(illuminanceLux), "Illuminance must be between 0 and 120,000 lux.");

        Id = LightMeasurementId.New();
        SourceMessageId = sourceMessageId;
        SensorId = sensorId;
        MeasuredAtUtc = measuredAtUtc;
        ReceivedAtUtc = receivedAtUtc;
        IlluminanceLux = illuminanceLux;
    }
}
