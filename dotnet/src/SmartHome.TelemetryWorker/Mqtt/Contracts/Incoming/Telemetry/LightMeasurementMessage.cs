using System.Text.Json.Serialization;

namespace SmartHome.TelemetryWorker.Mqtt.Contracts.Incoming.Telemetry;

public sealed class LightMeasurementMessage
{
    [JsonPropertyName("sourceMessageId")]
    public required long SourceMessageId { get; init; }

    [JsonPropertyName("measuredAtUtc")]
    public required DateTimeOffset MeasuredAtUtc { get; init; }

    [JsonPropertyName("illuminanceLux")]
    public decimal? IlluminanceLux { get; init; }
}
