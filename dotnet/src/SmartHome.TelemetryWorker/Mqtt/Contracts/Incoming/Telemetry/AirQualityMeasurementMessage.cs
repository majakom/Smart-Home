using System.Text.Json.Serialization;

namespace SmartHome.TelemetryWorker.Mqtt.Contracts.Incoming.Telemetry;

public sealed class AirQualityMeasurementMessage
{
    [JsonPropertyName("sourceMessageId")]
    public required long SourceMessageId { get; init; }

    [JsonPropertyName("measuredAtUtc")]
    public required DateTimeOffset MeasuredAtUtc { get; init; }

    [JsonPropertyName("pm25MicrogramsPerCubicMeter")]
    public decimal? Pm25MicrogramsPerCubicMeter { get; init; }

    [JsonPropertyName("pm10MicrogramsPerCubicMeter")]
    public decimal? Pm10MicrogramsPerCubicMeter { get; init; }
}
