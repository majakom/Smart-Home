using Microsoft.Extensions.DependencyInjection;
using SmartHome.Application.UseCases.Devices.GetDeviceById;
using SmartHome.Application.UseCases.Devices.GetDevices;
using SmartHome.Application.UseCases.Sensors.GetSensorById;
using SmartHome.Application.UseCases.Sensors.GetSensors;
using SmartHome.Application.UseCases.Telemetry.GetSensorClimateMeasurements;
using SmartHome.Application.UseCases.Telemetry.GetSensorAirQualityMeasurements;
using SmartHome.Application.UseCases.Telemetry.RecordClimateMeasurement;
using SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;

namespace SmartHome.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services
    )
    {
        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddSingleton<TelemetryQueryValidator>();

        services.AddSingleton<TelemetryRequestValidator>();
        services.AddSingleton<RecordAirQualityMeasurementRequestValidator>();
        services.AddSingleton<RecordClimateMeasurementRequestValidator>();

        services.AddScoped<GetDeviceByIdUseCase>();
        services.AddScoped<GetDevicesUseCase>();

        services.AddScoped<GetSensorByIdUseCase>();
        services.AddScoped<GetSensorsUseCase>();

        services.AddScoped<TelemetryQuerySensorValidator>();
        services.AddScoped<GetSensorAirQualityMeasurementsUseCase>();
        services.AddScoped<GetSensorClimateMeasurementsUseCase>();

        services.AddScoped<TelemetrySourceValidator>();
        services.AddScoped<RecordAirQualityMeasurementUseCase>();
        services.AddScoped<RecordClimateMeasurementUseCase>();

        return services;
    }
}
