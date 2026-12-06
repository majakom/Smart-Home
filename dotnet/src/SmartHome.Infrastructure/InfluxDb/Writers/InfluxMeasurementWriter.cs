using InfluxDB.Client;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Options;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;
using SmartHome.Infrastructure.InfluxDb.Configuration;
using SmartHome.Infrastructure.InfluxDb.Mapping;

namespace SmartHome.Infrastructure.InfluxDb.Writers;

public sealed class InfluxMeasurementWriter : ITimeSeriesWriter
{
    private readonly IWriteApiAsync _writeApi;
    private readonly InfluxDbOptions _options;
    private readonly InfluxPointMapper _pointMapper;

    public InfluxMeasurementWriter(
        IWriteApiAsync writeApi,
        IOptions<InfluxDbOptions> options,
        InfluxPointMapper pointMapper)
    {
        _writeApi = writeApi;
        _options = options.Value;
        _pointMapper = pointMapper;
    }

    public Task WriteClimateAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? relativeHumidityPercent,
        CancellationToken cancellationToken)
    {
        PointData? point = _pointMapper.MapClimate(
            sensorId,
            sourceMessageId,
            measuredAtUtc,
            temperatureCelsius,
            relativeHumidityPercent
        );

        return point is null
            ? Task.CompletedTask
            : WriteAsync(point, cancellationToken);
    }

    public Task WriteLightAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? illuminanceLux,
        CancellationToken cancellationToken)
    {
        PointData? point = _pointMapper.MapLight(
            sensorId,
            sourceMessageId,
            measuredAtUtc,
            illuminanceLux
        );

        return point is null
            ? Task.CompletedTask
            : WriteAsync(point, cancellationToken);
    }

    public Task WriteSoilAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? temperatureCelsius,
        decimal? moisturePercent,
        CancellationToken cancellationToken)
    {
        PointData? point = _pointMapper.MapSoil(
            sensorId,
            sourceMessageId,
            measuredAtUtc,
            temperatureCelsius,
            moisturePercent
        );

        return point is null
            ? Task.CompletedTask
            : WriteAsync(point, cancellationToken);
    }

    public Task WriteAirQualityAsync(
        SensorId sensorId,
        SourceMessageId sourceMessageId,
        DateTime measuredAtUtc,
        decimal? pm25MicrogramsPerCubicMeter,
        decimal? pm10MicrogramsPerCubicMeter,
        CancellationToken cancellationToken)
    {
        PointData? point = _pointMapper.MapAirQuality(
            sensorId,
            sourceMessageId,
            measuredAtUtc,
            pm25MicrogramsPerCubicMeter,
            pm10MicrogramsPerCubicMeter
        );

        return point is null
            ? Task.CompletedTask
            : WriteAsync(point, cancellationToken);
    }

    private Task WriteAsync(
        PointData point,
        CancellationToken cancellationToken)
    {
        return _writeApi.WritePointAsync(
            point,
            _options.Bucket,
            _options.Organization,
            cancellationToken
        );
    }
}
