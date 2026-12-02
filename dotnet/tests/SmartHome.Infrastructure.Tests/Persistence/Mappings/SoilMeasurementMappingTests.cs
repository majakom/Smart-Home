
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Tests.Persistence.Mappings;

public class SoilMeasurementMappingTests
    : PersistenceMappingTestBase
{
    [Fact]
    public void Model_MapsSoilMeasurementToExpectedTable()
    {
        // Assert
        Assert.Equal(
            "soil_measurements",
            GetEntityType<SoilMeasurement>().GetTableName()
        );
    }

    [Fact]
    public void Model_MapsSoilMeasurementIdAsPrimaryKey()
    {
        // Assert
        AssertPrimaryKey<SoilMeasurement>(
            nameof(SoilMeasurement.Id)
        );
    }

    [Fact]
    public void Model_MapsMeasurementValueObjectsToExpectedProviderTypes()
    {
        // Assert
        AssertProviderType<SoilMeasurement>(
            nameof(SoilMeasurement.Id),
            typeof(Guid)
        );

        AssertProviderType<SoilMeasurement>(
            nameof(SoilMeasurement.SourceMessageId),
            typeof(long)
        );

        AssertProviderType<SoilMeasurement>(
            nameof(SoilMeasurement.SensorId),
            typeof(Guid)
        );
    }

    [Fact]
    public void Model_MapsSensorRelationshipWithRestrictDeleteBehavior()
    {
        // Arrange
        IForeignKey foreignKey =
            GetForeignKey<SoilMeasurement>(
                nameof(SoilMeasurement.SensorId)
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
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.SourceMessageId)
            );

        IProperty measuredAtUtc =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.MeasuredAtUtc)
            );

        IProperty receivedAtUtc =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.ReceivedAtUtc)
            );

        IProperty temperature =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.TemperatureCelsius)
            );

        IProperty moisture =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.MoisturePercent)
            );

        // Assert
        Assert.False(sourceMessageId.IsNullable);
        Assert.False(measuredAtUtc.IsNullable);
        Assert.False(receivedAtUtc.IsNullable);
        Assert.True(temperature.IsNullable);
        Assert.True(moisture.IsNullable);
    }

    [Fact]
    public void Model_MapsExpectedMeasurementPrecision()
    {
        // Arrange
        IProperty temperature =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.TemperatureCelsius)
            );

        IProperty moisture =
            GetProperty<SoilMeasurement>(
                nameof(SoilMeasurement.MoisturePercent)
            );

        // Assert
        Assert.Equal(6, temperature.GetPrecision());
        Assert.Equal(2, temperature.GetScale());

        Assert.Equal(5, moisture.GetPrecision());
        Assert.Equal(2, moisture.GetScale());
    }

    [Fact]
    public void Model_MapsExpectedMeasurementIndexes()
    {
        // Arrange
        IEntityType measurement =
            GetEntityType<SoilMeasurement>();

        // Act
        IIndex uniqueIndex = Assert.Single(
        measurement.GetIndexes(),
        index => index.IsUnique &&
            index.Properties.Select(property => property.Name)
                .SequenceEqual(new[]
                {
                    nameof(SoilMeasurement.SensorId),
                    nameof(SoilMeasurement.SourceMessageId)
                })
        );

        IIndex measuredAtIndex = Assert.Single(
            measurement.GetIndexes(),
            index => index.Properties.Select(property => property.Name)
                .SequenceEqual(
                    new[]
                    {
                        nameof(SoilMeasurement.SensorId),
                        nameof(SoilMeasurement.MeasuredAtUtc)
                    }
                )
        );

        // Assert
        Assert.Equal(
            new[]
            {
                nameof(SoilMeasurement.SensorId),
                nameof(SoilMeasurement.SourceMessageId)
            },
            uniqueIndex.Properties.Select(property => property.Name)
        );

        Assert.False(measuredAtIndex.IsUnique);
    }
}
