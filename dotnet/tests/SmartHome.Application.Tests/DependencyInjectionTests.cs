using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Application.UseCases.Devices.GetDeviceById;
using SmartHome.Application.UseCases.Devices.GetDevices;
using SmartHome.Application.UseCases.Sensors.GetSensorById;
using SmartHome.Application.UseCases.Sensors.GetSensors;
using SmartHome.Application.UseCases.Telemetry.GetSensorAirQualityMeasurements;
using SmartHome.Application.UseCases.Telemetry.GetSensorClimateMeasurements;
using SmartHome.Application.UseCases.Telemetry.GetSensorLightMeasurements;
using SmartHome.Application.UseCases.Telemetry.GetSensorSoilMeasurements;
using SmartHome.Application.UseCases.Telemetry.RecordAirQualityMeasurement;
using SmartHome.Application.UseCases.Telemetry.RecordClimateMeasurement;
using SmartHome.Application.UseCases.Telemetry.RecordLightMeasurement;
using SmartHome.Application.UseCases.Telemetry.RecordSoilMeasurement;
using SmartHome.Application.UseCases.Telemetry.Shared.Validation;

namespace SmartHome.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersServicesWithCorrectLifetimes()
    {
        // Arrange
        ServiceCollection services = new();
        services.AddApplication();
        services.AddSingleton(Substitute.For<ISensorReader>());
        services.AddSingleton(Substitute.For<IDeviceReader>());
        services.AddSingleton(Substitute.For<IDevicePresenceWriter>());
        services.AddSingleton(Substitute.For<IAirQualityMeasurementReader>());
        services.AddSingleton(Substitute.For<IAirQualityMeasurementWriter>());
        services.AddSingleton(Substitute.For<IClimateMeasurementReader>());
        services.AddSingleton(Substitute.For<IClimateMeasurementWriter>());
        services.AddSingleton(Substitute.For<ILightMeasurementReader>());
        services.AddSingleton(Substitute.For<ILightMeasurementWriter>());
        services.AddSingleton(Substitute.For<ISoilMeasurementReader>());
        services.AddSingleton(Substitute.For<ISoilMeasurementWriter>());

        using ServiceProvider serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            }
        );

        // Act
        using IServiceScope scope1 = serviceProvider.CreateScope();
        using IServiceScope scope2 = serviceProvider.CreateScope();
        
        TelemetryQueryValidator? telemetryQueryValidator =
            scope1.ServiceProvider.GetService<TelemetryQueryValidator>();

        TelemetryRequestValidator? telemetryRequestValidator = 
            scope1.ServiceProvider.GetService<TelemetryRequestValidator>();

        RecordAirQualityMeasurementRequestValidator? recordAirQualityMeasurementRequestValidator =
            scope1.ServiceProvider.GetService<RecordAirQualityMeasurementRequestValidator>();

        RecordClimateMeasurementRequestValidator? recordClimateMeasurementRequestValidator = 
            scope1.ServiceProvider.GetService<RecordClimateMeasurementRequestValidator>();

        RecordLightMeasurementRequestValidator? recordLightMeasurementRequestValidator =
            scope1.ServiceProvider.GetService<RecordLightMeasurementRequestValidator>();

        RecordSoilMeasurementRequestValidator? recordSoilMeasurementRequestValidator =
            scope1.ServiceProvider.GetService<RecordSoilMeasurementRequestValidator>();

        GetDeviceByIdUseCase? getDeviceByIdUse =
            scope1.ServiceProvider.GetService<GetDeviceByIdUseCase>();

        GetDevicesUseCase? getDevicesUseCase =
            scope1.ServiceProvider.GetService<GetDevicesUseCase>();

        GetSensorByIdUseCase? getSensorByIdUseCase =
            scope1.ServiceProvider.GetService<GetSensorByIdUseCase>();

        GetSensorsUseCase? getSensorsUseCase =
            scope1.ServiceProvider.GetService<GetSensorsUseCase>();

        TelemetryQuerySensorValidator? telemetryQuerySensorValidator =
            scope1.ServiceProvider.GetService<TelemetryQuerySensorValidator>();

        GetSensorAirQualityMeasurementsUseCase? getSensorAirQualityMeasurementsUseCase =
            scope1.ServiceProvider.GetService<GetSensorAirQualityMeasurementsUseCase>();

        GetSensorClimateMeasurementsUseCase? getSensorClimateMeasurementsUseCase =
            scope1.ServiceProvider.GetService<GetSensorClimateMeasurementsUseCase>();

        GetSensorLightMeasurementsUseCase? getSensorLightMeasurementsUseCase =
            scope1.ServiceProvider.GetService<GetSensorLightMeasurementsUseCase>();

        GetSensorSoilMeasurementsUseCase? getSensorSoilMeasurementsUseCase =
            scope1.ServiceProvider.GetService<GetSensorSoilMeasurementsUseCase>();

        TelemetrySourceValidator? telemetrySourceValidator = 
            scope1.ServiceProvider.GetService<TelemetrySourceValidator>();

        RecordAirQualityMeasurementUseCase? recordAirQualityMeasurementUseCase =
            scope1.ServiceProvider.GetService<RecordAirQualityMeasurementUseCase>();

        RecordClimateMeasurementUseCase? recordClimateMeasurementUseCase = 
            scope1.ServiceProvider.GetService<RecordClimateMeasurementUseCase>();

        RecordLightMeasurementUseCase? recordLightMeasurementUseCase =
            scope1.ServiceProvider.GetService<RecordLightMeasurementUseCase>();

        RecordSoilMeasurementUseCase? recordSoilMeasurementUseCase =
            scope1.ServiceProvider.GetService<RecordSoilMeasurementUseCase>();

        // Assert
        Assert.NotNull(telemetryQueryValidator);

        Assert.NotNull(telemetryRequestValidator);
        Assert.NotNull(recordAirQualityMeasurementRequestValidator);
        Assert.NotNull(recordClimateMeasurementRequestValidator);
        Assert.NotNull(recordLightMeasurementRequestValidator);
        Assert.NotNull(recordSoilMeasurementRequestValidator);

        Assert.NotNull(getDeviceByIdUse);
        Assert.NotNull(getDevicesUseCase);

        Assert.NotNull(getSensorByIdUseCase);
        Assert.NotNull(getSensorsUseCase);

        Assert.NotNull(telemetryQuerySensorValidator);
        Assert.NotNull(getSensorAirQualityMeasurementsUseCase);
        Assert.NotNull(getSensorClimateMeasurementsUseCase);
        Assert.NotNull(getSensorLightMeasurementsUseCase);
        Assert.NotNull(getSensorSoilMeasurementsUseCase);
        
        Assert.NotNull(telemetrySourceValidator);
        Assert.NotNull(recordAirQualityMeasurementUseCase);
        Assert.NotNull(recordClimateMeasurementUseCase);
        Assert.NotNull(recordLightMeasurementUseCase);
        Assert.NotNull(recordSoilMeasurementUseCase);

        Assert.Same(
            scope1.ServiceProvider.GetRequiredService<TimeProvider>(),
            scope2.ServiceProvider.GetRequiredService<TimeProvider>()
        );

        Assert.Same(
            telemetryQueryValidator,
            scope2.ServiceProvider.GetRequiredService<TelemetryQueryValidator>()
        );
        
        Assert.Same(
            telemetryRequestValidator,
            scope2.ServiceProvider.GetRequiredService<TelemetryRequestValidator>()
        );

        Assert.Same(
            recordAirQualityMeasurementRequestValidator,
            scope2.ServiceProvider.GetRequiredService<RecordAirQualityMeasurementRequestValidator>()
        );

        Assert.Same(
            recordClimateMeasurementRequestValidator,
            scope2.ServiceProvider.GetRequiredService<RecordClimateMeasurementRequestValidator>()
        );

        Assert.Same(
            recordLightMeasurementRequestValidator,
            scope2.ServiceProvider.GetRequiredService<RecordLightMeasurementRequestValidator>()
        );

        Assert.Same(
            recordSoilMeasurementRequestValidator,
            scope2.ServiceProvider.GetRequiredService<RecordSoilMeasurementRequestValidator>()
        );

        Assert.NotSame(
            getDeviceByIdUse,
            scope2.ServiceProvider.GetRequiredService<GetDeviceByIdUseCase>()
        );

        Assert.NotSame(
            getDevicesUseCase,
            scope2.ServiceProvider.GetRequiredService<GetDevicesUseCase>()
        );

        Assert.NotSame(
            getSensorByIdUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorByIdUseCase>()
        );

        Assert.NotSame(
            getSensorsUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorsUseCase>()
        );

        Assert.NotSame(
            telemetryQuerySensorValidator,
            scope2.ServiceProvider.GetRequiredService<TelemetryQuerySensorValidator>()
        );

        Assert.NotSame(
            getSensorAirQualityMeasurementsUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorAirQualityMeasurementsUseCase>()
        );

        Assert.NotSame(
            getSensorClimateMeasurementsUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorClimateMeasurementsUseCase>()
        );

        Assert.NotSame(
            getSensorLightMeasurementsUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorLightMeasurementsUseCase>()
        );

        Assert.NotSame(
            getSensorSoilMeasurementsUseCase,
            scope2.ServiceProvider.GetRequiredService<GetSensorSoilMeasurementsUseCase>()
        );

        Assert.NotSame(
            telemetrySourceValidator,
            scope2.ServiceProvider.GetRequiredService<TelemetrySourceValidator>()
        );

        Assert.NotSame(
            recordAirQualityMeasurementUseCase,
            scope2.ServiceProvider.GetRequiredService<RecordAirQualityMeasurementUseCase>()
        );

        Assert.NotSame(
            recordClimateMeasurementUseCase,
            scope2.ServiceProvider.GetRequiredService<RecordClimateMeasurementUseCase>()
        );

        Assert.NotSame(
            recordLightMeasurementUseCase,
            scope2.ServiceProvider.GetRequiredService<RecordLightMeasurementUseCase>()
        );

        Assert.NotSame(
            recordSoilMeasurementUseCase,
            scope2.ServiceProvider.GetRequiredService<RecordSoilMeasurementUseCase>()
        );
    }
}
