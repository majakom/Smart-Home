using SmartHome.Domain.Sensors;

namespace SmartHome.TelemetryWorker.Mqtt.Topics.Telemetry;

public static class MqttTelemetryCategories
{
    public static bool TryParse(
        string value,
        out SensorCategory category
    )
    {
        switch (value)
        {
            case "air-quality":
                category = SensorCategory.AirQuality;
                return true;
            
            case "climate":
                category = SensorCategory.Climate;
                return true;

            case "light":
                category = SensorCategory.Light;
                return true;

            case "soil":
                category = SensorCategory.Soil;
                return true;

            default:
                category = default;
                return false;
        }
    }

    public static string GetName(SensorCategory category) =>
        category switch
        {
            SensorCategory.AirQuality => "air-quality",
            SensorCategory.Climate => "climate",
            SensorCategory.Light => "light",
            SensorCategory.Soil => "soil",
            _ => throw new ArgumentOutOfRangeException(
                nameof(category),
                category,
                "Unsupported MQTT telemetry category."
            )
        };
}
