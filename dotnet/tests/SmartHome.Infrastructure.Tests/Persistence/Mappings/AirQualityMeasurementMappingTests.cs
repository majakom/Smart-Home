using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Tests.Persistence.Mappings;

public class AirQualityMeasurementMappingTests
    : PersistenceMappingTestBase
{
    [Fact]
    public void Model_MapsAirQualityMeasurementToExpectedTable()
    {
        // Assert
        Assert.Equal(
            "air_quality_measurements",
            GetEntityType<AirQualityMeasurement>().GetTableName()
        );
    }

    [Fact]
    public void Model_MapsAirQualityMeasurementIdAsPrimaryKey()
    {
        // Assert
        AssertPrimaryKey<AirQualityMeasurement>(
            nameof(AirQualityMeasurement.Id)
        );
    }

    [Fact]
    public void Model_MapsMeasurementValueObjectsToExpectedProviderTypes()
    {
        // Assert
        AssertProviderType<AirQualityMeasurement>(
            nameof(AirQualityMeasurement.Id),
            typeof(Guid)
        );

        AssertProviderType<AirQualityMeasurement>(
            nameof(AirQualityMeasurement.SourceMessageId),
            typeof(long)
        );

        AssertProviderType<AirQualityMeasurement>(
            nameof(AirQualityMeasurement.SensorId),
            typeof(Guid)
        );
    }

    [Fact]
    public void Model_MapsSensorRelationshipWithRestrictDeleteBehavior()
    {
        // Arrange
        IForeignKey foreignKey = 
            GetForeignKey<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.SensorId)
            );

        // Assert
        Assert.Equal(
            typeof(Sensor),
            foreignKey.PrincipalEntityType.ClrType
        );

        Assert.True(foreignKey.IsRequired);
        Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void Model_MapsExpectedMeasurementPropertyConstraints()
    {
        // Arrange
        IProperty sourceMessageId = 
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.SourceMessageId)
            );

        IProperty measuredAtUtc = 
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.MeasuredAtUtc)
            );

        IProperty receivedAtUtc = 
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.ReceivedAtUtc)
            );

        IProperty pm25 =
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.Pm25MicrogramsPerCubicMeter)
            );

        IProperty pm10 =
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.Pm10MicrogramsPerCubicMeter)
            );

        // Assert
        Assert.False(sourceMessageId.IsNullable);
        Assert.False(measuredAtUtc.IsNullable);
        Assert.False(receivedAtUtc.IsNullable);
        Assert.True(pm25.IsNullable);
        Assert.True(pm10.IsNullable);
    }

    [Fact]
    public void Model_MapsExpectedMeasurementPrecision()
    {
        // Arrange
        IProperty pm25 = 
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.Pm25MicrogramsPerCubicMeter)
            );

        IProperty pm10 = 
            GetProperty<AirQualityMeasurement>(
                nameof(AirQualityMeasurement.Pm10MicrogramsPerCubicMeter)
            );

        // Assert
        Assert.Equal(5, pm25.GetPrecision());
        Assert.Equal(1, pm25.GetScale());

        Assert.Equal(5, pm10.GetPrecision());
        Assert.Equal(1, pm10.GetScale());
    }

    [Fact]
    public void Model_MapsExpectedMeasurementIndexes()
    {
        // Arrange
        IEntityType measurement = 
            GetEntityType<AirQualityMeasurement>();

        // Act
        IIndex uniqueIndex = Assert.Single(
            measurement.GetIndexes(),
            index => index.IsUnique &&
                index.Properties.Select(property => property.Name)
                    .SequenceEqual(new[]
                    {
                        nameof(AirQualityMeasurement.SensorId),
                        nameof(AirQualityMeasurement.SourceMessageId)
                    })
        );

        IIndex measuredAtIndex = Assert.Single(
            measurement.GetIndexes(),
            index => index.Properties.Select(property => property.Name)
                .SequenceEqual(new[]
                {
                    nameof(AirQualityMeasurement.SensorId),
                    nameof(AirQualityMeasurement.MeasuredAtUtc)
                })
        );

        // Assert
        Assert.Equal(
            new[]
            {
                nameof(AirQualityMeasurement.SensorId),
                nameof(AirQualityMeasurement.SourceMessageId)
            },
            uniqueIndex.Properties.Select(property => property.Name)
        );

        Assert.False(measuredAtIndex.IsUnique);
    }
}
