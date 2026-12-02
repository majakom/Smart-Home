using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartHome.Application.Abstractions.Devices;
using SmartHome.Application.Abstractions.Sensors;
using SmartHome.Application.Abstractions.Telemetry;
using SmartHome.Infrastructure.Persistence;
using SmartHome.Infrastructure.Persistence.Adapters.Devices;
using SmartHome.Infrastructure.Persistence.Adapters.Sensors;
using SmartHome.Infrastructure.Persistence.Adapters.Telemetry;

namespace SmartHome.Infrastructure.Tests;

public class DependencyInjectionTests
{
    private const string ConnectionString =
        "Host=localhost;Database=smarthome_tests;Username=test;Password=test";

    [Fact]
    public void AddInfrastructure_RegistersServicesWithScopedLifetime()
    {
        // Arrange
        ServiceCollection services = new();

        services.AddInfrastructure(ConnectionString);

        using ServiceProvider serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            }
        );

        using IServiceScope scope1 = serviceProvider.CreateScope();
        using IServiceScope scope2 = serviceProvider.CreateScope();

        // Act
        SmartHomeDbContext dbContext =
            scope1.ServiceProvider.GetRequiredService<SmartHomeDbContext>();

        IDevicePresenceWriter devicePresenceWriter =
            scope1.ServiceProvider.GetRequiredService<IDevicePresenceWriter>();

        IDeviceReader deviceReader =
            scope1.ServiceProvider.GetRequiredService<IDeviceReader>();

        ISensorReader sensorReader =
            scope1.ServiceProvider.GetRequiredService<ISensorReader>();

        IAirQualityMeasurementReader airQualityMeasurementReader =
            scope1.ServiceProvider.GetRequiredService<IAirQualityMeasurementReader>();

        IAirQualityMeasurementWriter airQualityMeasurementWriter =
            scope1.ServiceProvider.GetRequiredService<IAirQualityMeasurementWriter>();

        IClimateMeasurementReader climateMeasurementReader =
            scope1.ServiceProvider.GetRequiredService<IClimateMeasurementReader>();

        IClimateMeasurementWriter climateMeasurementWriter =
            scope1.ServiceProvider.GetRequiredService<IClimateMeasurementWriter>();

        ILightMeasurementReader lightMeasurementReader =
            scope1.ServiceProvider.GetRequiredService<ILightMeasurementReader>();

        ILightMeasurementWriter lightMeasurementWriter =
            scope1.ServiceProvider.GetRequiredService<ILightMeasurementWriter>();

        ISoilMeasurementReader soilMeasurementReader =
            scope1.ServiceProvider.GetRequiredService<ISoilMeasurementReader>();

        ISoilMeasurementWriter soilMeasurementWriter =
            scope1.ServiceProvider.GetRequiredService<ISoilMeasurementWriter>();

        // Assert
        Assert.IsType<EfDevicePresenceWriter>(devicePresenceWriter);
        Assert.IsType<EfDeviceReader>(deviceReader);
        
        Assert.IsType<EfSensorReader>(sensorReader);

        Assert.IsType<EfAirQualityMeasurementReader>(airQualityMeasurementReader);
        Assert.IsType<EfAirQualityMeasurementWriter>(airQualityMeasurementWriter);

        Assert.IsType<EfClimateMeasurementReader>(climateMeasurementReader);
        Assert.IsType<EfClimateMeasurementWriter>(climateMeasurementWriter);

        Assert.IsType<EfLightMeasurementReader>(lightMeasurementReader);
        Assert.IsType<EfLightMeasurementWriter>(lightMeasurementWriter);

        Assert.IsType<EfSoilMeasurementReader>(soilMeasurementReader);
        Assert.IsType<EfSoilMeasurementWriter>(soilMeasurementWriter);

        Assert.Same(
            dbContext,
            scope1.ServiceProvider.GetRequiredService<SmartHomeDbContext>()
        );

        Assert.Same(
            devicePresenceWriter,
            scope1.ServiceProvider.GetRequiredService<IDevicePresenceWriter>()
        );

        Assert.Same(
            deviceReader,
            scope1.ServiceProvider.GetRequiredService<IDeviceReader>()
        );

        Assert.Same(
            sensorReader,
            scope1.ServiceProvider.GetRequiredService<ISensorReader>()
        );

        Assert.Same(
            airQualityMeasurementReader,
            scope1.ServiceProvider.GetRequiredService<IAirQualityMeasurementReader>()
        );

        Assert.Same(
            airQualityMeasurementWriter,
            scope1.ServiceProvider.GetRequiredService<IAirQualityMeasurementWriter>()
        );

        Assert.Same(
            climateMeasurementReader,
            scope1.ServiceProvider.GetRequiredService<IClimateMeasurementReader>()
        );

        Assert.Same(
            climateMeasurementWriter,
            scope1.ServiceProvider.GetRequiredService<IClimateMeasurementWriter>()
        );

        Assert.Same(
            lightMeasurementReader,
            scope1.ServiceProvider.GetRequiredService<ILightMeasurementReader>()
        );

        Assert.Same(
            lightMeasurementWriter,
            scope1.ServiceProvider.GetRequiredService<ILightMeasurementWriter>()
        );

        Assert.Same(
            soilMeasurementReader,
            scope1.ServiceProvider.GetRequiredService<ISoilMeasurementReader>()
        );

        Assert.Same(
            soilMeasurementWriter,
            scope1.ServiceProvider.GetRequiredService<ISoilMeasurementWriter>()
        );

        Assert.NotSame(
            dbContext,
            scope2.ServiceProvider.GetRequiredService<SmartHomeDbContext>()
        );

        Assert.NotSame(
            devicePresenceWriter,
            scope2.ServiceProvider.GetRequiredService<IDevicePresenceWriter>()
        );

        Assert.NotSame(
            deviceReader,
            scope2.ServiceProvider.GetRequiredService<IDeviceReader>()
        );

        Assert.NotSame(
            sensorReader,
            scope2.ServiceProvider.GetRequiredService<ISensorReader>()
        );

        Assert.NotSame(
            airQualityMeasurementReader,
            scope2.ServiceProvider.GetRequiredService<IAirQualityMeasurementReader>()
        );

        Assert.NotSame(
            airQualityMeasurementWriter,
            scope2.ServiceProvider.GetRequiredService<IAirQualityMeasurementWriter>()
        );

        Assert.NotSame(
            climateMeasurementReader,
            scope2.ServiceProvider.GetRequiredService<IClimateMeasurementReader>()
        );

        Assert.NotSame(
            climateMeasurementWriter,
            scope2.ServiceProvider.GetRequiredService<IClimateMeasurementWriter>()
        );

        Assert.NotSame(
            lightMeasurementReader,
            scope2.ServiceProvider.GetRequiredService<ILightMeasurementReader>()
        );

        Assert.NotSame(
            lightMeasurementWriter,
            scope2.ServiceProvider.GetRequiredService<ILightMeasurementWriter>()
        );

        Assert.NotSame(
            soilMeasurementReader,
            scope2.ServiceProvider.GetRequiredService<ISoilMeasurementReader>()
        );

        Assert.NotSame(
            soilMeasurementWriter,
            scope2.ServiceProvider.GetRequiredService<ISoilMeasurementWriter>()
        );
    }

    [Fact]
    public void AddInfrastructure_ConfiguresPostgreSqlProvider()
    {
        // Arrange
        ServiceCollection services = new();

        services.AddInfrastructure(ConnectionString);

        using ServiceProvider serviceProvider = services.BuildServiceProvider();
        using IServiceScope scope = serviceProvider.CreateScope();

        // Act
        SmartHomeDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<SmartHomeDbContext>();

        // Assert
        Assert.True(dbContext.Database.IsNpgsql());
    }

    [Fact]
    public void AddInfrastructure_ThrowsArgumentNullExceptionWhenConnectionStringIsNull()
    {
        // Arrange
        ServiceCollection services = new();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => services.AddInfrastructure(null!)
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void AddInfrastructure_ThrowsWhenConnectionStringIsInvalid(string connectionString)
    {
        // Arrange
        ServiceCollection services = new();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => services.AddInfrastructure(connectionString!)
        );
    }
}
