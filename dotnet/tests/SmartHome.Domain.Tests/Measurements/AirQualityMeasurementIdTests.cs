using SmartHome.Domain.Measurements;

namespace SmartHome.Domain.Tests.Measurements;

public class AirQualityMeasurementIdTests
{
    [Fact]
    public void Constructor_PreservesProvidedValue()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act
        AirQualityMeasurementId measurementId = new(value);

        // Assert
        Assert.Equal(value, measurementId.Value);
    }

    [Fact]
    public void New_ReturnsNonEmptyId()
    {
        // Act
        AirQualityMeasurementId measurementId = AirQualityMeasurementId.New();

        // Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsTrue_WhenValueIsEmpty()
    {
        // Arrange
        AirQualityMeasurementId measurementId = new(Guid.Empty);

        // Act & Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void IsEmpty_ReturnsFalse_WhenValueIsNotEmpty()
    {
        // Arrange
        AirQualityMeasurementId measurementId = new(Guid.NewGuid());

        // Act & Assert
        Assert.False(measurementId.IsEmpty);
    }

    [Fact]
    public void Default_ReturnsEmptyId()
    {
        // Act
        AirQualityMeasurementId measurementId = default;

        // Assert
        Assert.True(measurementId.IsEmpty);
    }

    [Fact]
    public void Equals_ReturnsTrue_WhenValuesMatch()
    {
        // Arrange
        Guid value = Guid.NewGuid();

        // Act & Assert
        Assert.Equal(new AirQualityMeasurementId(value), new AirQualityMeasurementId(value));
    }
}
