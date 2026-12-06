namespace SmartHome.Infrastructure.InfluxDb.Configuration;

public sealed class InfluxDbOptions
{
    public const string SectionName = "InfluxDb";
    public string Url { get; init; } = string.Empty;
    public string Organization { get; init; } = string.Empty;
    public string Bucket { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}
