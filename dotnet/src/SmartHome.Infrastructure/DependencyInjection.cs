using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Infrastructure.InfluxDb.Configuration;
using SmartHome.Infrastructure.InfluxDb.Mapping;
using SmartHome.Infrastructure.Persistence;
using SmartHome.Infrastructure.Persistence.Adapters.Devices;
using SmartHome.Infrastructure.Persistence.Adapters.Sensors;
using SmartHome.Infrastructure.Persistence.Adapters.Telemetry;
using SmartHome.Infrastructure.InfluxDb.Writers;
using InfluxDB.Client;

namespace SmartHome.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<SmartHomeDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IDevicePresenceWriter, EfDevicePresenceWriter>();
        services.AddScoped<IDeviceReader, EfDeviceReader>();
        
        services.AddScoped<ISensorReader, EfSensorReader>();

        services.AddScoped<IAirQualityMeasurementReader, EfAirQualityMeasurementReader>();
        services.AddScoped<IAirQualityMeasurementWriter, EfAirQualityMeasurementWriter>();
        services.AddScoped<IClimateMeasurementReader, EfClimateMeasurementReader>();
        services.AddScoped<IClimateMeasurementWriter, EfClimateMeasurementWriter>();
        services.AddScoped<ILightMeasurementReader, EfLightMeasurementReader>();
        services.AddScoped<ILightMeasurementWriter, EfLightMeasurementWriter>();
        services.AddScoped<ISoilMeasurementReader, EfSoilMeasurementReader>();
        services.AddScoped<ISoilMeasurementWriter, EfSoilMeasurementWriter>();

        return services;
    }

    public static IServiceCollection AddInfluxDb(
        this IServiceCollection services)
    {
        services.AddSingleton<InfluxDBClient>(serviceProvider =>
        {
            InfluxDbOptions options =
                serviceProvider.GetRequiredService<IOptions<InfluxDbOptions>>().Value;

            InfluxDBClientOptions clientOptions =
                new InfluxDBClientOptions.Builder()
                    .Url(options.Url)
                    .AuthenticateToken(options.Token)
                    .TimeOut(TimeSpan.FromSeconds(5))
                    .Build();

            return new InfluxDBClient(clientOptions);
        });
        services.AddSingleton<IWriteApiAsync>(serviceProvider =>
            serviceProvider
                .GetRequiredService<InfluxDBClient>()
                .GetWriteApiAsync());
        services.AddSingleton<InfluxPointMapper>();
        services.AddSingleton<ITimeSeriesWriter, InfluxMeasurementWriter>();

        return services;
    }
}
