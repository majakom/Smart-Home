using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.InfluxDb.Mapping;

public sealed class InfluxPointMapper
{
    public PointData? MapClimate(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? relativeHumidityPercent)
    {
        if (temperatureCelsius is null && relativeHumidityPercent is null)
            return null;

        PointData point = CreatePoint(
            "climate",
            sensorId,
            sourceMessageId,
            measuredAtUtc
        );

        if (temperatureCelsius is decimal temperature)
            point = point.Field("temperature_celsius", temperature);

        if (relativeHumidityPercent is decimal humidity)
            point = point.Field("relative_humidity_percent", humidity);

        return point;
    }

    public PointData? MapLight(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? illuminanceLux)
    {
        if (illuminanceLux is null)
            return null;

        return CreatePoint("light", sensorId, sourceMessageId, measuredAtUtc)
            .Field("illuminance_lux", illuminanceLux.Value);
    }

    public PointData? MapSoil(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? moisturePercent)
    {
        if (temperatureCelsius is null && moisturePercent is null)
            return null;

        PointData point = CreatePoint(
            "soil",
            sensorId,
            sourceMessageId,
            measuredAtUtc
        );

        if (temperatureCelsius is decimal temperature)
            point = point.Field("temperature_celsius", temperature);

        if (moisturePercent is decimal moisture)
            point = point.Field("moisture_percent", moisture);

        return point;
    }

    public PointData? MapAirQuality(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? pm25MicrogramsPerCubicMeter,
        decimal? pm10MicrogramsPerCubicMeter)
    {
        if (pm25MicrogramsPerCubicMeter is null
            && pm10MicrogramsPerCubicMeter is null)
        {
            return null;
        }

        PointData point = CreatePoint(
            "air_quality",
            sensorId,
            sourceMessageId,
            measuredAtUtc
        );

        if (pm25MicrogramsPerCubicMeter is decimal pm25)
        {
            point = point.Field(
                "pm25_micrograms_per_cubic_meter",
                pm25
            );
        }

        if (pm10MicrogramsPerCubicMeter is decimal pm10)
        {
            point = point.Field(
                "pm10_micrograms_per_cubic_meter",
                pm10
            );
        }

        return point;
    }

    private static PointData CreatePoint(
        string measurement,
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc)
    {
        return PointData.Measurement(measurement)
            .Tag("sensor_id", sensorId.Value.ToString("D"))
            .Field("source_message_id", sourceMessageId.Value)
            .Timestamp(measuredAtUtc, WritePrecision.Ns);
    }
}
