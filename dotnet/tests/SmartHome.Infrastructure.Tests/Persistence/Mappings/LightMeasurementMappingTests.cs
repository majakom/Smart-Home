
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SmartHome.Domain.Measurements;
using SmartHome.Domain.Sensors;

namespace SmartHome.Infrastructure.Tests.Persistence.Mappings;

public class LightMeasurementMappingTests
    : PersistenceMappingTestBase
{
    [Fact]
    public void Model_MapsLightMeasurementToExpectedTable()
    {
        // Assert
        Assert.Equal(
            "light_measurements",
            GetEntityType<LightMeasurement>().GetTableName()
        );
    }

    [Fact]
    public void Model_MapsLightMeasurementIdAsPrimaryKey()
    {
        // Assert
        AssertPrimaryKey<LightMeasurement>(
            nameof(LightMeasurement.Id)
        );
    }

    [Fact]
    public void Model_MapsMeasurementValueObjectsToExpectedProviderTypes()
    {
        // Assert
        AssertProviderType<LightMeasurement>(
            nameof(LightMeasurement.Id),
            typeof(Guid)
        );

        AssertProviderType<LightMeasurement>(
            nameof(LightMeasurement.SourceMessageId),
            typeof(long)
        );

        AssertProviderType<LightMeasurement>(
            nameof(LightMeasurement.SensorId),
            typeof(Guid)
        );
    }

    [Fact]
    public void Model_MapsSensorRelationshipWithRestrictDeleteBehavior()
    {
        // Arrange
        IForeignKey foreignKey =
            GetForeignKey<LightMeasurement>(
                nameof(LightMeasurement.SensorId)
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
            GetProperty<LightMeasurement>(
                nameof(LightMeasurement.SourceMessageId)
            );

        IProperty measuredAtUtc =
            GetProperty<LightMeasurement>(
                nameof(LightMeasurement.MeasuredAtUtc)
            );

        IProperty receivedAtUtc =
            GetProperty<LightMeasurement>(
                nameof(LightMeasurement.ReceivedAtUtc)
            );

        IProperty illuminance =
            GetProperty<LightMeasurement>(
                nameof(LightMeasurement.IlluminanceLux)
            );

        // Assert
        Assert.False(sourceMessageId.IsNullable);
        Assert.False(measuredAtUtc.IsNullable);
        Assert.False(receivedAtUtc.IsNullable);
        Assert.True(illuminance.IsNullable);
    }

    [Fact]
    public void Model_MapsExpectedMeasurementPrecision()
    {
        // Arrange
        IProperty illuminance =
            GetProperty<LightMeasurement>(
                nameof(LightMeasurement.IlluminanceLux)
            );

        // Assert
        Assert.Equal(11, illuminance.GetPrecision());
        Assert.Equal(5, illuminance.GetScale());
    }

    [Fact]
    public void Model_MapsExpectedMeasurementIndexes()
    {
        // Arrange
        IEntityType measurement =
            GetEntityType<LightMeasurement>();

        // Act
        IIndex uniqueIndex = Assert.Single(
        measurement.GetIndexes(),
        index => index.IsUnique &&
            index.Properties.Select(property => property.Name)
                .SequenceEqual(new[]
                {
                    nameof(LightMeasurement.SensorId),
                    nameof(LightMeasurement.SourceMessageId)
                })
        );

        IIndex measuredAtIndex = Assert.Single(
            measurement.GetIndexes(),
            index => index.Properties.Select(property => property.Name)
                .SequenceEqual(
                    new[]
                    {
                        nameof(LightMeasurement.SensorId),
                        nameof(LightMeasurement.MeasuredAtUtc)
                    }
                )
        );

        // Assert
        Assert.Equal(
            new[]
            {
                nameof(LightMeasurement.SensorId),
                nameof(LightMeasurement.SourceMessageId)
            },
            uniqueIndex.Properties.Select(property => property.Name)
        );

        Assert.False(measuredAtIndex.IsUnique);
    }
}
